import { useEffect, useRef, useState } from "react";
import * as AppService from "../bindings/AppService";
import { AboutPage } from "./AboutPage";

/**
 * Content of the dedicated About window (opened from Help -> About, loaded at "#about").
 * The native window starts hidden; once the version info is in, this reports its content height
 * so the backend can size the window to fit (no scrollbars) and show it.
 */
export function AboutDialog() {
  const contentRef = useRef<HTMLDivElement>(null);
  const [ready, setReady] = useState(false);

  useEffect(() => {
    const content = contentRef.current;
    if (!ready || !content) return;

    const fit = () => {
      const root = content.parentElement!;
      const style = getComputedStyle(root);
      const height =
        content.offsetHeight + parseFloat(style.paddingTop) + parseFloat(style.paddingBottom);
      AppService.FitWindowHeight(Math.ceil(height)).catch(() => {});
    };

    // Fires once on observe (first fit shows the window), then whenever the content height changes
    const observer = new ResizeObserver(fit);
    observer.observe(content);
    return () => observer.disconnect();
  }, [ready]);

  return (
    <div ref={contentRef} className="flex flex-col gap-4">
      <AboutPage onLoaded={() => setReady(true)} />
      <div className="flex justify-center pt-2">
        <button
          type="button"
          autoFocus
          onClick={() => AppService.CloseWindow().catch(() => {})}
          className="px-8 py-1.5 text-sm font-medium rounded-md bg-indigo-600 text-white hover:bg-indigo-500 transition-colors"
        >
          OK
        </button>
      </div>
    </div>
  );
}
