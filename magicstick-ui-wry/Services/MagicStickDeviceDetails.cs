namespace MagicStickUI.Services;

/// <summary>
/// Detailed device info for the Photino bridge (product, serial, status, battery).
/// </summary>
public class MagicStickDeviceDetails
{
    public string Product { get; set; }
    public string Serial { get; set; }
    public string Manufacturer { get; set; }
    public string DongleStatus { get; set; }
    public string KeyboardStatus { get; set; }
    public int? BatteryLevel { get; set; }
    public string BatteryStatus { get; set; }
}
