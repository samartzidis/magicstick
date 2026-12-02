using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Wry.NET.Bridge;
using Wry.NET;

namespace MagicStickUI.Services;

/// <summary>
/// Bridge service exposing application-level operations to the frontend.
/// Mirrors the legacy Go <c>AppService</c> (tray icon, dark mode, etc.).
/// </summary>
[BridgeService]
public class AppService
{
    private readonly WryBridge _bridge;
    private readonly TrayIconService _trayIcon;

    private readonly Action<WryWindow> _windowSized;
    private readonly Action<WryWindow> _windowClosing;

    public AppService(WryBridge bridge, TrayIconService trayIcon, Action<WryWindow> windowSized = null,
        Action<WryWindow> windowClosing = null)
    {
        _bridge = bridge;
        _trayIcon = trayIcon;
        _windowSized = windowSized;
        _windowClosing = windowClosing;
    }

    /// <summary>
    /// Returns application and runtime version information.
    /// </summary>
    public VersionInfo GetVersionInfo()
    {
        var asm = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
        var appVersion = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                      ?? asm.GetName().Version?.ToString()
                      ?? "unknown";

        var webViewVersion = WryApp.GetWebViewVersion() ?? "—";

        return new VersionInfo
        {
            AppVersion = appVersion,
            DotNetVersion = RuntimeInformation.FrameworkDescription,
            WebViewVersion = webViewVersion,
        };
    }

    /// <summary>
    /// Closes the window that made this call (used by the About dialog's OK button).
    /// </summary>
    public void CloseWindow(CallContext ctx)
    {
        var window = ctx.Window;
        if (window == null) return;
        _windowClosing?.Invoke(window); // lets the app re-enable a modal dialog's owner before it closes
        window.Close();
    }

    /// <summary>
    /// Sets the calling window's height (logical pixels, width unchanged) so its content fits without
    /// scrollbars. Used by the About dialog, which stays hidden until its first fit.
    /// </summary>
    public void FitWindowHeight(CallContext ctx, int height)
    {
        var window = ctx.Window;
        if (window == null || height <= 0) return;
        var (width, _) = window.Size;
        window.Size = (width, height);
        _windowSized?.Invoke(window);
    }

    /// <summary>
    /// Opens <paramref name="url"/> in the user's default browser. Only http(s) URLs are accepted.
    /// </summary>
    public void OpenUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            throw new ArgumentException("Only http(s) URLs can be opened.", nameof(url));

        Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
    }

    /// <summary>
    /// Returns true if the app is running on Windows (e.g. to show Windows-specific UI like "Start with Windows").
    /// </summary>
    public bool IsWindows()
    {
        return OperatingSystem.IsWindows();
    }

    /// <summary>
    /// Returns true if Windows uses dark mode theme.
    /// Called by the frontend TrayIconManager to select icon variants.
    /// </summary>
    public bool IsDarkMode()
    {
        return TrayIconService.IsDarkMode();
    }

    /// <summary>
    /// Blends multiple icon PNGs and returns the result as PNG bytes (base64 in JSON).
    /// <paramref name="iconPaths"/> are filenames like "Battery_dark.png", "Indicator_90.png".
    /// Matching legacy Go <c>AppService.BlendIconData(iconPaths)</c>.
    /// </summary>
    public byte[] BlendIconData(string[] iconPaths)
    {
        return _trayIcon.BlendIconData(iconPaths);
    }

    /// <summary>
    /// Updates the system tray icon with the provided PNG icon data.
    /// Matching legacy Go <c>AppService.UpdateTrayIcon(iconData)</c>.
    /// </summary>
    public void UpdateTrayIcon(byte[] iconData)
    {
        _trayIcon.UpdateTrayIcon(iconData);
    }

    /// <summary>
    /// Updates the system tray tooltip text.
    /// Matching legacy Go <c>AppService.UpdateTrayTooltip(tooltip)</c>.
    /// </summary>
    public void UpdateTrayTooltip(string tooltip)
    {
        _trayIcon.UpdateTrayTooltip(tooltip);
    }

    private const string RunKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValueName = "MagicStickUI";
    private const string AppKeyPath = @"SOFTWARE\MagicStickUI";
    private const string StartMinimizedValueName = "StartMinimized";

    /// <summary>
    /// Returns true if the app is set to start automatically with Windows (Current User Run key).
    /// On non-Windows platforms, always returns false.
    /// </summary>
    public bool GetAutoStart()
    {
        if (!OperatingSystem.IsWindows())
            return false;

        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false);
        return key?.GetValue(RunValueName) != null;
    }

    /// <summary>
    /// Enables or disables automatic start with Windows.
    /// No-op on non-Windows platforms.
    /// </summary>
    public void SetAutoStart(bool enable)
    {
        if (!OperatingSystem.IsWindows())
            return;

        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
        if (key == null) return;

        if (enable)
        {
            var exePath = Environment.ProcessPath;
            if (!string.IsNullOrEmpty(exePath))
                key.SetValue(RunValueName, exePath);
        }
        else
        {
            key.DeleteValue(RunValueName, false);
        }
    }

    /// <summary>
    /// Returns true if the app is set to start minimized (window hidden at launch).
    /// Only applies on Windows. On non-Windows platforms, always returns false.
    /// </summary>
    public bool GetStartMinimized()
    {
        if (!OperatingSystem.IsWindows())
            return false;

        using var key = Registry.CurrentUser.OpenSubKey(AppKeyPath, false);
        if (key?.GetValue(StartMinimizedValueName) is int i)
            return i != 0;
        return false;
    }

    /// <summary>
    /// Enables or disables start minimized. When enabled, the main window is hidden at startup (Windows only).
    /// No-op on non-Windows platforms.
    /// </summary>
    public void SetStartMinimized(bool enable)
    {
        if (!OperatingSystem.IsWindows())
            return;

        using var key = Registry.CurrentUser.CreateSubKey(AppKeyPath, true);
        key?.SetValue(StartMinimizedValueName, enable ? 1 : 0, RegistryValueKind.DWord);
    }
}
