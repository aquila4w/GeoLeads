"use client";

import { useEffect, useRef, useState, type ReactNode } from "react";
import {
  OverlayDrawer,
  DrawerHeader,
  DrawerHeaderNavigation,
  DrawerHeaderTitle,
  DrawerBody,
  Dropdown,
  Option,
  Badge,
  Spinner,
  Body1,
  Subtitle2,
  Title3,
  Button,
  makeStyles,
  tokens,
  type OverlayDrawerProps,
  type BadgeProps,
} from "@fluentui/react-components";
import {
  PersonRegular,
  DismissRegular,
  CheckmarkCircleRegular,
} from "@fluentui/react-icons";
import { api } from "@/lib/api";
import type { LeadDetail, LeadStatus } from "@/lib/types";

const useStyles = makeStyles({
  body: { display: "flex", flexDirection: "column", gap: "20px", padding: "20px" },
  identity: { display: "flex", flexDirection: "column", gap: "6px" },
  titleRow: { display: "flex", alignItems: "center", gap: "8px", flexWrap: "wrap" },
  // The status card draws the eye to the one actionable control in the panel.
  statusCard: {
    display: "flex",
    flexDirection: "column",
    gap: "8px",
    padding: "16px",
    backgroundColor: tokens.colorNeutralBackground2,
    borderRadius: "8px",
    border: `1px solid ${tokens.colorNeutralStroke2}`,
  },
  statusLabelRow: {
    display: "flex",
    alignItems: "center",
    justifyContent: "space-between",
  },
  dropdown: { width: "100%" },
  feedback: {
    display: "inline-flex",
    alignItems: "center",
    gap: "4px",
    color: tokens.colorPaletteGreenForeground1,
  },
  fields: { display: "flex", flexDirection: "column", gap: "14px" },
  field: { display: "flex", flexDirection: "column", gap: "2px" },
  fieldLabel: { color: tokens.colorNeutralForeground3 },
  actions: { display: "flex", justifyContent: "flex-end", marginTop: "4px" },
  loading: { display: "flex", justifyContent: "center", padding: "40px 0" },
  headerTitle: { display: "flex", alignItems: "center", gap: "8px" },
  headerIcon: { fontSize: "20px" },
});

// Semantic color per workflow step so the status is recognizable at a glance.
function statusColor(name?: string | null): BadgeProps["color"] {
  switch ((name ?? "").toLowerCase()) {
    case "new":
      return "brand";
    case "contacted":
      return "warning";
    case "qualified":
      return "success";
    case "closed":
      return "subtle";
    default:
      return "brand";
  }
}

function Field({ label, children }: { label: string; children: ReactNode }) {
  const styles = useStyles();
  return (
    <div className={styles.field}>
      <Subtitle2 as="span" className={styles.fieldLabel}>
        {label}
      </Subtitle2>
      <Body1>{children}</Body1>
    </div>
  );
}

interface Props {
  leadId: number | null;
  statuses: LeadStatus[];
  open: boolean;
  onOpenChange: OverlayDrawerProps["onOpenChange"];
  onClose: () => void;
}

// The shell stays mounted so the drawer can animate in/out, and it always
// renders a close button (so the dialog always has a focusable element).
export function LeadDrawer({ leadId, statuses, open, onOpenChange, onClose }: Props) {
  const styles = useStyles();
  return (
    <OverlayDrawer position="end" size="medium" open={open} onOpenChange={onOpenChange}>
      <DrawerHeader>
        <DrawerHeaderNavigation>
          <Button
            appearance="subtle"
            icon={<DismissRegular />}
            aria-label="Close"
            onClick={onClose}
          />
        </DrawerHeaderNavigation>
        <DrawerHeaderTitle>
          <div className={styles.headerTitle}>
            <PersonRegular className={styles.headerIcon} />
            <Subtitle2 as="span">Lead details</Subtitle2>
          </div>
        </DrawerHeaderTitle>
      </DrawerHeader>
      <DrawerBody>
        {leadId != null && (
          <LeadDrawerContent key={leadId} leadId={leadId} statuses={statuses} onClose={onClose} />
        )}
      </DrawerBody>
    </OverlayDrawer>
  );
}

// Keyed by leadId, so state resets through remount (no setState-in-effect).
interface ContentProps {
  leadId: number;
  statuses: LeadStatus[];
  onClose: () => void;
}

function LeadDrawerContent({ leadId, statuses, onClose }: ContentProps) {
  const styles = useStyles();
  const [lead, setLead] = useState<LeadDetail | null>(null);
  const [saving, setSaving] = useState(false);
  const [saved, setSaved] = useState(false);
  const savedTimer = useRef<ReturnType<typeof setTimeout> | null>(null);

  useEffect(
    () => () => {
      if (savedTimer.current) clearTimeout(savedTimer.current);
    },
    [],
  );

  useEffect(() => {
    api.getLead(leadId).then(setLead).catch(() => setLead(null));
  }, [leadId]);

  async function onOptionSelect(_: unknown, data: { optionValue?: string }) {
    if (!lead || data.optionValue == null) return;
    const leadStatusId = Number(data.optionValue);
    const next = statuses.find((s) => s.id === leadStatusId)?.status ?? null;

    setSaving(true);
    setSaved(false);
    const ok = await api.updateLeadStatus(lead.id, leadStatusId);
    setSaving(false);
    if (ok) {
      setLead({ ...lead, leadStatusId, leadStatus: next });
      setSaved(true);
      if (savedTimer.current) clearTimeout(savedTimer.current);
      savedTimer.current = setTimeout(() => setSaved(false), 2500);
    }
  }

  if (!lead) {
    return (
      <div className={styles.loading}>
        <Spinner />
      </div>
    );
  }

  const statusName = lead.leadStatus ?? null;
  const selected = lead.leadStatusId != null ? [String(lead.leadStatusId)] : [];

  return (
    <div className={styles.body}>
      <div className={styles.identity}>
        <div className={styles.titleRow}>
          <Title3 as="h2">{lead.name ?? `Lead #${lead.id}`}</Title3>
          <Badge appearance="tint" color={statusColor(statusName)} size="medium">
            {statusName ?? "—"}
          </Badge>
        </div>
      </div>

      <section className={styles.statusCard}>
        <div className={styles.statusLabelRow}>
          <Subtitle2 as="span">Update status</Subtitle2>
          {saving ? (
            <Spinner size="tiny" />
          ) : saved ? (
            <span className={styles.feedback}>
              <CheckmarkCircleRegular /> Saved
            </span>
          ) : null}
        </div>
        <Dropdown
          className={styles.dropdown}
          // Fluent pins the Dropdown root to min-width 250px; allow it to
          // shrink so it never overflows the drawer body.
          style={{ minWidth: 0 }}
          placeholder="Select a status"
          value={statusName ?? ""}
          selectedOptions={selected}
          onOptionSelect={onOptionSelect}
        >
          {statuses.map((s) => (
            <Option key={s.id} value={String(s.id)}>
              {s.status}
            </Option>
          ))}
        </Dropdown>
        <Body1 as="span" className={styles.fieldLabel}>
          Choose a value to update this lead&apos;s status.
        </Body1>
      </section>

      <div className={styles.fields}>
        <Field label="Address">{lead.address || "—"}</Field>
        <Field label="Owner / Renter">{lead.ownerType || "—"}</Field>
        <Field label="Home size">
          {lead.homeSize != null ? `${lead.homeSize.toLocaleString()} sq. ft.` : "—"}
        </Field>
        <Field label="Resident since">{lead.residentSince ?? "—"}</Field>
        <Field label="Bedrooms">{lead.bedroomCount ?? "—"}</Field>
        <Field label="Income">{lead.income || "—"}</Field>
        <Field label="Home value">{lead.homeValue || "—"}</Field>
        <Field label="Phone">{lead.phoneNumber || "—"}</Field>
      </div>

      <div className={styles.actions}>
        <Button appearance="primary" onClick={onClose}>
          Close
        </Button>
      </div>
    </div>
  );
}
