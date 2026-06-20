import type {
  LeadDetail,
  LeadStatus,
  LeadSummary,
  Participant,
} from "./types";

// Empty in development so calls are relative ("/api/...") and hit the Next
// rewrite proxy. In production, set NEXT_PUBLIC_API_BASE_URL to the API origin.
const BASE = process.env.NEXT_PUBLIC_API_BASE_URL ?? "";

async function req<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE}${path}`, {
    headers: { "Content-Type": "application/json", ...(init?.headers ?? {}) },
    ...init,
  });

  if (!res.ok) {
    throw new Error(`${init?.method ?? "GET"} ${path} -> ${res.status}`);
  }
  if (res.status === 204) {
    return undefined as T;
  }

  const text = await res.text();
  return (text ? JSON.parse(text) : undefined) as T;
}

export const api = {
  getParticipants: () => req<Participant[]>("/api/participants"),
  getParticipant: (id: number) => req<Participant>(`/api/participants/${id}`),
  getLeads: () => req<LeadSummary[]>("/api/leads"),
  getLead: (id: number) => req<LeadDetail>(`/api/leads/${id}`),
  updateLeadStatus: (id: number, leadStatusId: number) =>
    req<boolean>(`/api/leads/${id}/status`, {
      method: "PATCH",
      body: JSON.stringify({ leadStatusId }),
    }),
  getLeadStatuses: () => req<LeadStatus[]>("/api/lead-statuses"),
};
