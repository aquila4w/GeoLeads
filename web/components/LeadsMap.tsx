"use client";

import dynamic from "next/dynamic";
import { useCallback, useEffect, useState } from "react";
import { type OverlayDrawerProps } from "@fluentui/react-components";
import { api } from "@/lib/api";
import type { LeadStatus } from "@/lib/types";
import { LeadDrawer } from "./LeadDrawer";

// Leaflet touches window at import time, so the map must be client-only.
// In Next, next/dynamic({ ssr: false }) has to live in a client component.
const LeafletMap = dynamic(
  () => import("./LeafletMap").then((m) => m.LeafletMap),
  {
    ssr: false,
    loading: () => <div style={{ height: "100vh", width: "100%" }} />,
  },
);

export function LeadsMap() {
  const [statuses, setStatuses] = useState<LeadStatus[]>([]);
  const [selectedId, setSelectedId] = useState<number | null>(null);

  useEffect(() => {
    api.getLeadStatuses().then(setStatuses).catch(() => {});
  }, []);

  // Stable identity so LeafletMap's marker effect doesn't re-run each render.
  const onLeadClick = useCallback((id: number) => setSelectedId(id), []);

  const onOpenChange: OverlayDrawerProps["onOpenChange"] = (_, data) => {
    if (!data.open) setSelectedId(null);
  };

  return (
    <>
      <LeafletMap onLeadClick={onLeadClick} />
      <LeadDrawer
        leadId={selectedId}
        statuses={statuses}
        open={selectedId !== null}
        onOpenChange={onOpenChange}
        onClose={() => setSelectedId(null)}
      />
    </>
  );
}
