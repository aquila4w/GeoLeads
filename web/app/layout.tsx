import type { Metadata } from "next";
import { RootProviders } from "@/components/RootProviders";
import "./globals.css";

export const metadata: Metadata = {
  title: "GeoLeads",
  description: "Lead management with a map-first interface.",
};

export default function RootLayout({
  children,
}: Readonly<{ children: React.ReactNode }>) {
  return (
    <html lang="en">
      <body>
        <RootProviders>{children}</RootProviders>
      </body>
    </html>
  );
}
