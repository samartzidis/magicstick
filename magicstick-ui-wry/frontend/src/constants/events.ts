/**
 * Event names emitted by the .NET backend via Photino.Bridge.
 * Must match the strings used in C# bridge.Emit() calls.
 */
export const Events = {
  BatteryReport: "batteryReport",
  KeyboardDisconnected: "keyboardDisconnected",
  KeyboardConnected: "keyboardConnected",
  DeviceDisconnected: "deviceDisconnected",
} as const;
