"use client";

import { useEffect, useState } from "react";
import {
  Table,
  TableHeader,
  TableRow,
  TableHeaderCell,
  TableBody,
  TableCell,
  Link,
  Title3,
  makeStyles,
  type OverlayDrawerProps,
} from "@fluentui/react-components";
import { api } from "@/lib/api";
import type { Participant } from "@/lib/types";
import { ParticipantDrawer } from "./ParticipantDrawer";

const useStyles = makeStyles({
  root: { display: "flex", flexDirection: "column", gap: "12px", padding: "16px" },
});

export function ParticipantsTable() {
  const styles = useStyles();
  const [participants, setParticipants] = useState<Participant[]>([]);
  const [selectedId, setSelectedId] = useState<number | null>(null);

  useEffect(() => {
    api.getParticipants().then(setParticipants).catch(() => setParticipants([]));
  }, []);

  const onOpenChange: OverlayDrawerProps["onOpenChange"] = (_, data) => {
    if (!data.open) setSelectedId(null);
  };

  return (
    <div className={styles.root}>
      <Title3>Participants</Title3>
      <Table>
        <TableHeader>
          <TableRow>
            <TableHeaderCell>Participant Id</TableHeaderCell>
            <TableHeaderCell>First Name</TableHeaderCell>
            <TableHeaderCell>Last Name</TableHeaderCell>
            <TableHeaderCell>Email</TableHeaderCell>
            <TableHeaderCell>Phone Number</TableHeaderCell>
          </TableRow>
        </TableHeader>
        <TableBody>
          {participants.map((p) => (
            <TableRow key={p.id}>
              <TableCell>
                <Link onClick={() => setSelectedId(p.id)}>{p.id}</Link>
              </TableCell>
              <TableCell>{p.firstName}</TableCell>
              <TableCell>{p.lastName}</TableCell>
              <TableCell>{p.email}</TableCell>
              <TableCell>{p.phoneNumber ?? ""}</TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
      <ParticipantDrawer
        participantId={selectedId}
        open={selectedId !== null}
        onOpenChange={onOpenChange}
        onClose={() => setSelectedId(null)}
      />
    </div>
  );
}
