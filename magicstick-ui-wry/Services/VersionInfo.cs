namespace MagicStickUI.Services;

/// <summary>
/// DTO for version information returned by AppService.GetVersionInfo().
/// </summary>
public class VersionInfo
{
    public string AppVersion { get; set; }
    public string DotNetVersion { get; set; }
    public string WebViewVersion { get; set; }
}
