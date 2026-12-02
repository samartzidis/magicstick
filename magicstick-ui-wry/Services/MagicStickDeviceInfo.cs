namespace MagicStickUI.Services;

/// <summary>
/// Serializable device info for the Photino bridge.
/// </summary>
public class MagicStickDeviceInfo
{
    public string SerialNumber { get; set; }
    public string ProductName { get; set; }
    public int ProductVersion { get; set; }
}
