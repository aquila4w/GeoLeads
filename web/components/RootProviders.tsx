"use client";

import { FluentProvider, webLightTheme } from "@fluentui/react-components";
import type { ReactNode } from "react";

// Fluent UI v9 components read design tokens from FluentProvider's context, so
// it must wrap the whole app. Using SVG icons (@fluentui/react-icons) means
// there is no icon-font CDN dependency.
export function RootProviders({ children }: { children: ReactNode }) {
  return <FluentProvider theme={webLightTheme}>{children}</FluentProvider>;
}
