"use client";

import { useEffect, useRef } from "react";
import L from "leaflet";
import "leaflet/dist/leaflet.css";
import { api } from "@/lib/api";
import type { LeadSummary } from "@/lib/types";

const DEFAULT_CENTER: [number, number] = [47.58036, -117.55478];
const SATELLITE_TILES =
  "https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}";
const LABELS_TILES =
  "https://server.arcgisonline.com/ArcGIS/rest/services/Reference/World_Boundaries_and_Places/MapServer/tile/{z}/{y}/{x}";

const leadIcon = L.divIcon({
  className: "",
  html: '<div style="width:18px;height:18px;background:#e81123;border:2px solid #fff;border-radius:50% 50% 50% 0;transform:rotate(-45deg);box-shadow:0 1px 4px rgba(0,0,0,.6)"></div>',
  iconSize: [18, 18],
  iconAnchor: [9, 18],
});

export function LeafletMap({ onLeadClick }: { onLeadClick: (id: number) => void }) {
  const containerRef = useRef<HTMLDivElement>(null);
  const mapRef = useRef<L.Map | null>(null);

  useEffect(() => {
    if (!containerRef.current || mapRef.current) return;

    const map = L.map(containerRef.current, {
      center: DEFAULT_CENTER,
      zoom: 18,
      maxZoom: 19,
    });
    mapRef.current = map;

    L.tileLayer(SATELLITE_TILES, {
      attribution:
        "Tiles &copy; Esri, Source: Esri, Maxar, Earthstar Geographics",
      maxZoom: 19,
    }).addTo(map);

    L.tileLayer(LABELS_TILES, { maxZoom: 19 }).addTo(map);

    return () => {
      map.remove();
      mapRef.current = null;
    };
  }, []);

  useEffect(() => {
    let active = true;
    let layer: L.LayerGroup | null = null;

    api.getLeads().then((leads: LeadSummary[]) => {
      const map = mapRef.current;
      if (!active || !map) return;
      const layerGroup = L.layerGroup().addTo(map);
      layer = layerGroup;
      leads.forEach((lead) => {
        if (!lead.location) return;
        L.marker([lead.location.lat, lead.location.lng], { icon: leadIcon })
          .addTo(layerGroup)
          .on("click", () => onLeadClick(lead.id));
      });
    });

    return () => {
      active = false;
      const layerToRemove = layer;
      const map = mapRef.current;
      if (layerToRemove && map) map.removeLayer(layerToRemove);
    };
  }, [onLeadClick]);

  return <div ref={containerRef} style={{ height: "100vh", width: "100%" }} />;
}
