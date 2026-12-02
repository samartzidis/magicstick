using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Drawing = System.Drawing;
using WinForms = System.Windows.Forms;

namespace MagicStickUI.Services;

/// <summary>
/// Internal helper that manages the system tray icon. Loads and blends
/// embedded PNG icon layers and sets them on a WinForms <see cref="WinForms.NotifyIcon"/>.
/// The NotifyIcon lives on a dedicated STA thread with its own message loop, so it is
/// independent of the Wry event loop; all public members are safe to call from any thread.
/// Not a bridge service - exposed to the frontend via <see cref="AppService"/>.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class TrayIconService : IDisposable
{
    private readonly Assembly _assembly;
    private readonly string _resourcePrefix;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger _logger;

    private readonly Thread _trayThread;
    private SynchronizationContext _trayContext;
    private WinForms.NotifyIcon _notifyIcon;
    private WinForms.ContextMenuStrip _contextMenu;
    private Drawing.Icon _currentIcon;
    private bool _disposed;

    /// <summary>Raised (on the tray thread) when the tray icon is left-clicked.</summary>
    public event EventHandler Clicked;

    /// <summary>Raised (on the tray thread) when "Exit" is chosen from the tray icon's right-click menu.</summary>
    public event EventHandler ExitRequested;

    /// <param name="icoData">Initial icon as .ico file bytes (may be null).</param>
    /// <param name="tooltip">Initial tooltip text.</param>
    /// <param name="loggerFactory">Logger factory.</param>
    public TrayIconService(byte[] icoData, string tooltip, ILoggerFactory loggerFactory)
    {
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
        _logger = loggerFactory.CreateLogger<TrayIconService>();
        _assembly = Assembly.GetExecutingAssembly();
        _resourcePrefix = _assembly.GetName().Name + ".Assets.Icons.";

        Exception startupError = null;
        using var ready = new ManualResetEventSlim();

        _trayThread = new Thread(() => TrayThreadMain(icoData, tooltip, ready, ex => startupError = ex))
        {
            IsBackground = true,
            Name = "TrayIcon"
        };
        _trayThread.SetApartmentState(ApartmentState.STA);
        _trayThread.Start();
        ready.Wait();

        if (startupError != null)
            throw new InvalidOperationException("Failed to create tray icon", startupError);
    }

    private void TrayThreadMain(byte[] icoData, string tooltip, ManualResetEventSlim ready, Action<Exception> onError)
    {
        try
        {
            _trayContext = new WinForms.WindowsFormsSynchronizationContext();
            SynchronizationContext.SetSynchronizationContext(_trayContext);

            _notifyIcon = new WinForms.NotifyIcon { Text = TruncateTooltip(tooltip) };
            if (icoData != null)
            {
                using var ms = new MemoryStream(icoData);
                _currentIcon = new Drawing.Icon(ms, WinForms.SystemInformation.SmallIconSize);
                _notifyIcon.Icon = _currentIcon;
            }

            // Right-click menu: just Exit, since there is otherwise no direct way to quit while the
            // window is hidden (minimised to tray, or "Start minimized"). NotifyIcon shows it on
            // right-click only, so left-click stays our own show/hide toggle.
            _contextMenu = new WinForms.ContextMenuStrip();
            _contextMenu.Items.Add("Exit", null, (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty));
            _notifyIcon.ContextMenuStrip = _contextMenu;

            _notifyIcon.MouseUp += (_, e) =>
            {
                if (e.Button == WinForms.MouseButtons.Left)
                    Clicked?.Invoke(this, EventArgs.Empty);
            };
            _notifyIcon.Visible = true;
        }
        catch (Exception ex)
        {
            onError(ex);
            ready.Set();
            return;
        }

        ready.Set();

        // Pump messages for the NotifyIcon until Dispose() calls ExitThread.
        WinForms.Application.Run();

        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _contextMenu?.Dispose();
        _currentIcon?.Dispose();
    }

    /// <summary>Run an action on the tray thread, logging (not throwing) failures.</summary>
    private void PostToTray(string operation, Action action)
    {
        if (_disposed || _trayContext == null)
            return;

        _trayContext.Post(_ =>
        {
            try { action(); }
            catch (Exception ex) { _logger.LogError(ex, "{Operation} failed", operation); }
        }, null);
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;

        _trayContext?.Post(_ => WinForms.Application.ExitThread(), null);
        if (!_trayThread.Join(TimeSpan.FromSeconds(2)))
            _logger.LogWarning("Tray thread did not exit in time");
    }

    public byte[] BlendIconData(string[] iconNames)
    {
        if (iconNames == null || iconNames.Length == 0)
            return null;

        var layers = new List<Drawing.Bitmap>();
        try
        {
            foreach (var name in iconNames)
                layers.Add(LoadEmbeddedPng(name));

            using var blended = BlendImages(layers);
            using var ms = new MemoryStream();
            blended.Save(ms, Drawing.Imaging.ImageFormat.Png);
            return ms.ToArray();
        }
        finally
        {
            foreach (var img in layers)
                img.Dispose();
        }
    }

    public void UpdateTrayIcon(byte[] pngData)
    {
        if (pngData == null || pngData.Length == 0)
        {
            _logger.LogWarning("UpdateTrayIcon - called with null data");
            return;
        }

        var hash = ComputeIconHash(pngData);
        _logger.LogInformation("UpdateTrayIcon - Hash: {Hash}", hash);

        PostToTray(nameof(UpdateTrayIcon), () =>
        {
            var newIcon = CreateIconFromPng(pngData);
            var oldIcon = _currentIcon;
            _notifyIcon.Icon = newIcon;
            _currentIcon = newIcon;
            oldIcon?.Dispose();
        });
    }

    /// <summary>
    /// Convert PNG bytes into an owned <see cref="Drawing.Icon"/> sized for the tray.
    /// Must be called on the tray thread.
    /// </summary>
    private static Drawing.Icon CreateIconFromPng(byte[] pngData)
    {
        using var ms = new MemoryStream(pngData);
        using var source = new Drawing.Bitmap(ms);

        var size = WinForms.SystemInformation.SmallIconSize;
        using var scaled = new Drawing.Bitmap(size.Width, size.Height, Drawing.Imaging.PixelFormat.Format32bppArgb);
        using (var g = Drawing.Graphics.FromImage(scaled))
        {
            // The icon art is pixel-aligned (48px). Smooth filters at integer ratios (48->16 at 100%,
            // 48->24 at 150%) average the 1-px outlines into a grey halo, so use nearest-neighbour
            // there; fall back to bicubic for non-integer ratios (e.g. 20px at 125%) to avoid uneven lines.
            var integerRatio = source.Width % size.Width == 0 && source.Height % size.Height == 0;
            g.InterpolationMode = integerRatio
                ? Drawing.Drawing2D.InterpolationMode.NearestNeighbor
                : Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = integerRatio
                ? Drawing.Drawing2D.PixelOffsetMode.Half
                : Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.DrawImage(source, new Drawing.Rectangle(0, 0, size.Width, size.Height));
        }

        var hIcon = scaled.GetHicon();
        try
        {
            // FromHandle does not own the handle; Clone() makes an owned copy.
            using var unowned = Drawing.Icon.FromHandle(hIcon);
            return (Drawing.Icon)unowned.Clone();
        }
        finally
        {
            DestroyIcon(hIcon);
        }
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr hIcon);

    private static string TruncateTooltip(string tooltip)
    {
        // NotifyIcon.Text is limited to 127 characters
        return tooltip?.Length > 127 ? tooltip[..127] : tooltip ?? "";
    }

    private static string ComputeIconHash(byte[] data)
    {
        if (data == null || data.Length == 0)
            return "null";

        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(data);

        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash)
            sb.Append(b.ToString("x2"));

        return sb.ToString();
    }

    public void UpdateTrayTooltip(string tooltip)
    {
        _logger.LogInformation($"UpdateTrayTooltip: {tooltip}");

        var text = TruncateTooltip(tooltip);
        PostToTray(nameof(UpdateTrayTooltip), () => _notifyIcon.Text = text);
    }

    public static bool IsDarkMode()
    {
        if (!OperatingSystem.IsWindows())
            return true;

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            if (key == null) return true;

            var value = key.GetValue("AppsUseLightTheme");
            if (value is int intVal) return intVal == 0;
            return true;
        }
        catch
        {
            return true;
        }
    }

    /// <summary>Alpha-composite the layers, centred, onto a transparent canvas of the largest layer's size.</summary>
    private static Drawing.Bitmap BlendImages(List<Drawing.Bitmap> images)
    {
        var w = images.Max(i => i.Width);
        var h = images.Max(i => i.Height);

        var result = new Drawing.Bitmap(w, h, Drawing.Imaging.PixelFormat.Format32bppArgb); // transparent canvas
        using var g = Drawing.Graphics.FromImage(result);
        g.CompositingMode = Drawing.Drawing2D.CompositingMode.SourceOver;

        foreach (var img in images)
        {
            var x = (w - img.Width) / 2;
            var y = (h - img.Height) / 2;
            // Explicit size: DrawImage(img, x, y) would rescale by the image's DPI
            g.DrawImage(img, new Drawing.Rectangle(x, y, img.Width, img.Height));
        }

        return result;
    }

    private Drawing.Bitmap LoadEmbeddedPng(string fileName)
    {
        var resourceName = _resourcePrefix + fileName;
        using var stream = _assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
            throw new Exception($"Embedded resource {resourceName} not found");

        // GDI+ needs the source stream for the bitmap's lifetime, so copy it before the stream closes
        using var decoded = new Drawing.Bitmap(stream);
        return new Drawing.Bitmap(decoded);
    }
}
