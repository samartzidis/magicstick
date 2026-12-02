import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import App from "./App";
import { AboutDialog } from "./pages/AboutDialog";
import "./index.css";

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    {window.location.hash === "#about" ? <AboutDialog /> : <App />}
  </StrictMode>
);
