using System.Reflection;
using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using Wry.NET.Bridge;
using Wry.NET;
using MagicStickUI.Services;
using MagicStickUI.MagicStick;

namespace MagicStickUI;

class Program
{
    private const string SingleInstanceMutexName = "MagicStickUISingleInstanceMutex";

    [STAThread]
    static void Main(string[] args)
    {
        using var mutex = new Mutex(true, SingleInstanceMutexName, out var createdNew);
        if (!createdNew)
            return; // Another instance is already running

        using var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Debug);
        });

        using var deviceManager = new MagicStickDeviceManager(loggerFactory);
        deviceManager.Start();

        using var app = new WryApp();

        // Set up the bridge and register services
        using var bridge = new WryBridge(app, loggerFactory.CreateLogger<WryBridge>());
        bridge.RegisterService(new DeviceManagerService(bridge, deviceManager));

        // Resolve dev URL from CLI arg (--dev-url=...) or environment variable
        var devUrl = args.FirstOrDefault(a => a.StartsWith("--dev-url="))?.Split('=', 2)[1]
                  ?? Environment.GetEnvironmentVariable("WRY_DEV_URL");

        // Prepare frontend (URL + protocol if embedded/disk) so we can pass at create time
        var options = new WryWindowCreateOptions();
        options.SetFrontend(devUrl: devUrl, assembly: Assembly.GetExecutingAssembly(), loggerFactory: loggerFactory);
        options.Title = "MagicStick";
        options.Width = 900;
        options.Height = 700;
        options.MinSize = (900, 700);
        options.DefaultContextMenus = false;
        options.SkipTaskbar = true;

        var iconResourceName = Assembly.GetExecutingAssembly().GetName().Name + ".Assets.Icons.app.ico";
        var iconBytes = LoadEmbeddedResource(iconResourceName);

        options.AddBridge(bridge);
        // Hidden until first page load finishes to avoid white flash; show logic in onCreated
        options.Visible = false;

        // Tray icon (WinForms NotifyIcon on its own thread; set up before Run so it's ready)
        using var trayIconService = new TrayIconService(iconBytes, "MagicStickUI", loggerFactory);
        WryWindow mainWindow = null;
        WryWindow aboutWindow = null;
        bridge.RegisterService(new AppService(bridge, trayIconService, sized =>
        {
            // The About page reports its content height once loaded; reveal it only then
            if (sized == aboutWindow && !sized.Visible)
            {
                CenterOver(mainWindow, sized);
                ShowWindow(sized);
            }
        }, closing =>
        {
            // About is modal: re-enable its owner before the dialog closes
            if (closing == aboutWindow)
                SetModalOwnerEnabled(mainWindow, true);
        }));

        // Native menu bar (File -> Exit, Help -> About). Clicks are raised on the main thread.
        var menu = new WryMenu
        {
            new WrySubmenu("&File")
            {
                new WryMenuItem("E&xit", onClick: () => app.Exit(0)),
            },
            new WrySubmenu("&Help")
            {
                new WryMenuItem("&About", onClick: () =>
                {
                    if (mainWindow == null) return;
                    ShowWindow(mainWindow); // an owned window is hidden while its owner is
                    if (aboutWindow != null)
                    {
                        ShowWindow(aboutWindow);
                        return;
                    }
                    OpenAboutWindow(app, bridge, mainWindow, options, iconBytes, w => aboutWindow = w);
                }),
            },
        };
        options.Menu = menu;

        app.CreateWindow(options: options, onCreated: window =>
        {
            mainWindow = window;
            if (iconBytes != null)
                window.SetIcon(iconBytes);
            window.Center();

            window.PageLoad += (_, e) =>
            {
                if (e.Event == WryPageLoadEvent.Finished)
                {
                    // Show window after first load unless "Start minimized" is set (Windows)
                    if (!GetStartMinimizedFromRegistry())
                        window.Visible = true;
                }
            };

            // Raised on the tray thread; WryWindow setters marshal to the main thread.
            trayIconService.Clicked += (_, _) => ToggleWindow(window);
            // Also raised on the tray thread; exit from the main (event loop) thread.
            trayIconService.ExitRequested += (_, _) => window.Dispatch(_ => app.Exit(0));

            SubscribeHideWhenMinimised(window);
        });

        app.Run();

        deviceManager.Stop();
    }

    private const string AppKeyPath = @"SOFTWARE\MagicStickUI";
    private const string StartMinimizedValueName = "StartMinimized";

    [SupportedOSPlatform("windows")]
    private static bool GetStartMinimizedFromRegistry()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(AppKeyPath, false);
            if (key?.GetValue(StartMinimizedValueName) is int i)
                return i != 0;
        }
        catch { /* ignore */ }
        return false;
    }

    [SupportedOSPlatform("windows")]
    private static void SubscribeHideWhenMinimised(WryWindow window)
    {
        window.Resized += (_, _) => ApplyHideWhenMinimised(window);
        window.PageLoad += (_, _) => ApplyHideWhenMinimised(window);
    }

    [SupportedOSPlatform("windows")]
    private static void ApplyHideWhenMinimised(WryWindow window)
    {
        if (!window.IsLive) return;
        if (window.Minimized)
        {
            window.Visible = false;
            window.Minimized = false;
        }
    }

    private static byte[] LoadEmbeddedResource(string resourceName)
    {
        var asm = Assembly.GetExecutingAssembly();
        using var stream = asm.GetManifestResourceStream(resourceName);
        if (stream == null) return null;
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        var bytes = ms.ToArray();
        return bytes.Length > 0 ? bytes : null;
    }

    private static void ToggleWindow(WryWindow window)
    {
        if (window.Visible)
            window.Visible = false;
        else
            ShowWindow(window);
    }

    /// <summary>
    /// Opens the About dialog: a fixed-size window owned by the main window (stays on top of it and
    /// closes with it) that loads the same frontend at <c>#about</c>.
    /// </summary>
    private static void OpenAboutWindow(WryApp app, WryBridge bridge, WryWindow owner,
        WryWindowCreateOptions mainOptions, byte[] iconBytes, Action<WryWindow> setAboutWindow)
    {
        var aboutOptions = new WryWindowCreateOptions
        {
            Title = "About MagicStick",
            Url = mainOptions.Url + "#about",
            Protocols = mainOptions.Protocols,
            Width = 520,
            Height = 450,
            Resizable = false,
            Maximizable = false,
            Minimizable = false,
            DefaultContextMenus = false,
            SkipTaskbar = true,
            Visible = false,
        };
        aboutOptions.AddBridge(bridge);

        app.CreateWindow(owner, aboutOptions, onCreated: window =>
        {
            setAboutWindow(window);
            // Modal: block input to the owner until the dialog closes (OK button re-enables via
            // AppService.CloseWindow; the title-bar X is caught by CloseRequested)
            SetModalOwnerEnabled(owner, false);
            window.CloseRequested += (_, _) => SetModalOwnerEnabled(owner, true);
            window.WindowDestroyed += (_, _) =>
            {
                SetModalOwnerEnabled(owner, true); // safety net
                setAboutWindow(null);
            };
            if (iconBytes != null)
                window.SetIcon(iconBytes);
            window.PageLoad += (_, e) =>
            {
                if (e.Event != WryPageLoadEvent.Finished) return;
                // Normally the page's FitWindowHeight call shows the window; fall back if it never comes
                _ = Task.Delay(3000).ContinueWith(_ =>
                {
                    if (window.IsLive && !window.Visible)
                    {
                        CenterOver(owner, window);
                        ShowWindow(window);
                    }
                });
            };
        });
    }

    /// <summary>Windows only: other platforms have no window enable/disable, so dialogs are not modal there.</summary>
    private static void SetModalOwnerEnabled(WryWindow owner, bool enabled)
    {
        if (owner != null && OperatingSystem.IsWindows())
            owner.Enabled = enabled;
    }

    private static void CenterOver(WryWindow owner, WryWindow window)
    {
        var (ox, oy) = owner.Position;
        var (ow, oh) = owner.Size;
        var (w, h) = window.Size;
        window.Position = (ox + (ow - w) / 2, oy + (oh - h) / 2);
    }

    private static void ShowWindow(WryWindow window)
    {
        window.Visible = true;
        window.Topmost = true;
        window.Topmost = false;
    }
}
