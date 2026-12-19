import { useState, useEffect, useCallback } from "react";
import * as AppService from "../bindings/AppService";
import { Checkbox } from "../components/Checkbox";

/** Settings of this app (not of a device), so the page works without a device connected. */
export function ApplicationSettingsPage() {
  const [isWindows, setIsWindows] = useState<boolean | null>(null);
  const [autoStart, setAutoStart] = useState(false);
  const [startMinimized, setStartMinimized] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Detect Windows: the startup options are Windows only
  useEffect(() => {
    AppService.IsWindows().then(setIsWindows).catch(() => setIsWindows(false));
  }, []);

  // Load auto-start and start-minimized (Windows only)
  useEffect(() => {
    if (!isWindows) return;
    AppService.GetAutoStart().then(setAutoStart).catch(() => {});
    AppService.GetStartMinimized().then(setStartMinimized).catch(() => {});
  }, [isWindows]);

  const handleAutoStartChange = useCallback(async (checked: boolean) => {
    setError(null);
    try {
      await AppService.SetAutoStart(checked);
      setAutoStart(checked);
    } catch {
      setError("Failed to update start with Windows setting.");
    }
  }, []);

  const handleStartMinimizedChange = useCallback(async (checked: boolean) => {
    setError(null);
    try {
      await AppService.SetStartMinimized(checked);
      setStartMinimized(checked);
    } catch {
      setError("Failed to update start minimized setting.");
    }
  }, []);

  if (isWindows === null) return null;

  return (
    <div className="flex flex-col gap-4">
      {error && (
        <div className="text-red-700 dark:text-red-400 px-4 py-2 bg-red-50 dark:bg-red-900/20 rounded-md text-sm">
          {error}
        </div>
      )}

      <div className="py-5 px-6 border border-gray-200 dark:border-[#3a3a3a] rounded-lg bg-black/[0.02] dark:bg-white/[0.03]">
        {isWindows ? (
          <div className="flex flex-col gap-4">
            <Checkbox
              id="auto-start"
              label="Automatically start with Windows"
              description="Launch MagicStick when you sign in to Windows."
              checked={autoStart}
              onChange={handleAutoStartChange}
            />
            <Checkbox
              id="start-minimized"
              label="Start minimized"
              description="Hide the window at startup. Open it from the tray icon."
              checked={startMinimized}
              onChange={handleStartMinimizedChange}
            />
          </div>
        ) : (
          <p className="text-gray-500 dark:text-gray-400 m-0">
            Startup options are only available on Windows.
          </p>
        )}
      </div>
    </div>
  );
}
