"use client";

import { useEffect, useState, type ReactNode } from "react";
import {
  OverlayDrawer,
  DrawerHeader,
  DrawerHeaderNavigation,
  DrawerHeaderTitle,
  DrawerBody,
  Body1,
  Subtitle1,
  Subtitle2,
  Title3,
  Spinner,
  Button,
  makeStyles,
  tokens,
  type OverlayDrawerProps,
} from "@fluentui/react-components";
import { PersonRegular, DismissRegular } from "@fluentui/react-icons";
import { api } from "@/lib/api";
import type { Participant } from "@/lib/types";

const useStyles = makeStyles({
  body: { display: "flex", flexDirection: "column", gap: "12px", padding: "20px" },
  fields: { display: "flex", flexDirection: "column", gap: "14px" },
  field: { display: "flex", flexDirection: "column", gap: "2px" },
  fieldLabel: { color: tokens.colorNeutralForeground3 },
  loading: { display: "flex", justifyContent: "center", padding: "40px 0" },
  headerTitle: { display: "flex", alignItems: "center", gap: "8px" },
  headerIcon: { fontSize: "20px" },
});

interface Props {
  participantId: number | null;
  open: boolean;
  onOpenChange: OverlayDrawerProps["onOpenChange"];
  onClose: () => void;
}

// The shell stays mounted so the drawer can animate in/out, and it always
// renders a close button (so the dialog always has a focusable element).
export function ParticipantDrawer({ participantId, open, onOpenChange, onClose }: Props) {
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
            <Subtitle2 as="span">Participant details</Subtitle2>
          </div>
        </DrawerHeaderTitle>
      </DrawerHeader>
      <DrawerBody>
        {participantId != null && (
          <ParticipantDrawerContent key={participantId} participantId={participantId} />
        )}
      </DrawerBody>
    </OverlayDrawer>
  );
}

// Keyed by participantId, so state resets through remount (no setState-in-effect).
function ParticipantDrawerContent({ participantId }: { participantId: number }) {
  const styles = useStyles();
  const [participant, setParticipant] = useState<Participant | null>(null);

  useEffect(() => {
    api.getParticipant(participantId).then(setParticipant).catch(() => setParticipant(null));
  }, [participantId]);

  if (!participant) {
    return (
      <div className={styles.loading}>
        <Spinner />
      </div>
    );
  }

  return (
    <div className={styles.body}>
      <Title3 as="h2">
        {participant.firstName} {participant.lastName}
      </Title3>
      <div className={styles.fields}>
        <Field label="Participant ID">{participant.id}</Field>
        <Field label="Email">{participant.email}</Field>
        <Field label="Phone">{participant.phoneNumber || "—"}</Field>
      </div>
    </div>
  );
}

function Field({ label, children }: { label: string; children: ReactNode }) {
  const styles = useStyles();
  return (
    <div className={styles.field}>
      <Subtitle1 as="span" className={styles.fieldLabel}>
        {label}
      </Subtitle1>
      <Body1>{children}</Body1>
    </div>
  );
}
