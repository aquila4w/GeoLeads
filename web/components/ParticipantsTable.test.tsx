import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { RootProviders } from "@/components/RootProviders";
import { api } from "@/lib/api";
import { ParticipantsTable } from "./ParticipantsTable";

vi.mock("@/lib/api", () => ({
  api: {
    getParticipants: vi.fn(),
    getParticipant: vi.fn(),
    getLeads: vi.fn(),
    getLead: vi.fn(),
    updateLeadStatus: vi.fn(),
    getLeadStatuses: vi.fn(),
  },
}));

function renderTable() {
  return render(
    <RootProviders>
      <ParticipantsTable />
    </RootProviders>,
  );
}

describe("ParticipantsTable", () => {
  it("renders participants returned by the API", async () => {
    vi.mocked(api.getParticipants).mockResolvedValue([
      {
        id: 1,
        firstName: "Alice",
        lastName: "Anderson",
        email: "alice@example.com",
        phoneNumber: "555-0101",
      },
      {
        id: 2,
        firstName: "Bob",
        lastName: "Brown",
        email: "bob@example.com",
        phoneNumber: null,
      },
    ]);

    renderTable();

    expect(await screen.findByText("Alice")).toBeInTheDocument();
    expect(screen.getByText("bob@example.com")).toBeInTheDocument();
  });

  it("opens the participant drawer when the id link is clicked", async () => {
    vi.mocked(api.getParticipants).mockResolvedValue([
      {
        id: 5,
        firstName: "Carol",
        lastName: "Clark",
        email: "carol@example.com",
        phoneNumber: "555-0105",
      },
    ]);
    // Drawer-only phone value so we can tell the drawer actually opened.
    vi.mocked(api.getParticipant).mockResolvedValue({
      id: 5,
      firstName: "Carol",
      lastName: "Clark",
      email: "carol@example.com",
      phoneNumber: "999-DRAWER",
    });

    renderTable();

    fireEvent.click(await screen.findByText("5"));

    await waitFor(() =>
      expect(screen.getByText("999-DRAWER")).toBeInTheDocument(),
    );
    expect(api.getParticipant).toHaveBeenCalledWith(5);
  });
});
