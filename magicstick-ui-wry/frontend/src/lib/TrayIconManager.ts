import * as AppService from "../bindings/AppService";
import type { MagicStickDeviceDetails } from "../types";

/**
 * Manages the system tray icon from the frontend, mirroring the legacy
 * magicstick-ui TrayIconManager.ts. Determines which icon layers to
 * blend and calls backend AppService methods to update the tray.
 */
export class TrayIconManager {
  private isDarkMode: boolean = true;

  constructor() {
    this.loadThemeFromBackend();
  }

  private async loadThemeFromBackend() {
    try {
      this.isDarkMode = await AppService.IsDarkMode();
    } catch {
      this.isDarkMode = true;
    }
  }

  // Icon name helpers (matching legacy thresholds)

  private getIndicatorIcon(level: number): string {
    if (level >= 100) return "Indicator_100.png";
    if (level >= 90) return "Indicator_90.png";
    if (level >= 80) return "Indicator_80.png";
    if (level >= 70) return "Indicator_70.png";
    if (level >= 60) return "Indicator_60.png";
    if (level >= 50) return "Indicator_50.png";
    if (level >= 40) return "Indicator_40.png";
    if (level >= 30) return "Indicator_30.png";
    if (level >= 20) return "Indicator_20.png";
    if (level >= 10) return "Indicator_10.png";
    return "Indicator_1.png";
  }

  private getBaseIcon(): string {
    return this.isDarkMode ? "Battery_dark.png" : "Battery.png";
  }

  private getChargingIcon(): string {
    return this.isDarkMode ? "Charging_dark.png" : "Charging.png";
  }

  private getMissingIcon(): string {
    return this.isDarkMode ? "Missing_dark.png" : "Missing.png";
  }

  // Public update methods (matching legacy TrayIconManager.ts)

  /**
   * Update tray icon with battery data.
   * Blends: base + indicator + optional charging overlay.
   */
  async updateBatteryIcon(details: MagicStickDeviceDetails) {
    try {
      if (details.batteryLevel == null) return;

      const iconPaths = [this.getBaseIcon(), this.getIndicatorIcon(details.batteryLevel)];

      const isCharging = details.batteryStatus === "Charging";
      const isDischarging = details.batteryStatus === "Discharging";

      if (isCharging) {
        iconPaths.push(this.getChargingIcon());
      }

      const iconData = await AppService.BlendIconData(iconPaths);
      await AppService.UpdateTrayIcon(iconData);

      const statusSuffix = isCharging
        ? " (charging)"
        : isDischarging
          ? " (discharging)"
          : "";
      const tooltip = `MagicStick - ${details.batteryLevel}%${statusSuffix}`;
      await AppService.UpdateTrayTooltip(tooltip);
    } catch {
      // Best-effort
    }
  }

  /**
   * Update tray icon for missing/disconnected device.
   */
  async updateMissingIcon() {
    try {
      const iconPaths = [this.getBaseIcon(), this.getMissingIcon()];
      const iconData = await AppService.BlendIconData(iconPaths);
      await AppService.UpdateTrayIcon(iconData);
      await AppService.UpdateTrayTooltip("MagicStick - No device connected");
    } catch {
      // Best-effort
    }
  }

  /**
   * Update tray icon for connected device (no battery data yet).
   */
  async updateConnectedIcon() {
    try {
      const iconPaths = [this.getBaseIcon()];
      const iconData = await AppService.BlendIconData(iconPaths);
      await AppService.UpdateTrayIcon(iconData);
      await AppService.UpdateTrayTooltip("MagicStick - Connected");
    } catch {
      // Best-effort
    }
  }
}
