import { afterEach, describe, expect, it, vi } from "vitest";

function makeResponse(status: number, body: unknown): Response {
  return {
    ok: status >= 200 && status < 300,
    status,
    text: () =>
      Promise.resolve(body === undefined ? "" : JSON.stringify(body)),
  } as Response;
}

describe("api client", () => {
  afterEach(() => {
    vi.restoreAllMocks();
    vi.unstubAllEnvs();
    vi.resetModules();
  });

  it("returns parsed JSON for a GET on a relative URL", async () => {
    const { api } = await import("./api");
    const fetchMock = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValue(makeResponse(200, [{ id: 1 }]));

    const result = await api.getLeads();

    expect(result).toEqual([{ id: 1 }]);
    expect(fetchMock).toHaveBeenCalledWith("/api/leads", expect.any(Object));
  });

  it("sends PATCH with leadStatusId in the body", async () => {
    const { api } = await import("./api");
    const fetchMock = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValue(makeResponse(200, true));

    const result = await api.updateLeadStatus(7, 3);

    expect(result).toBe(true);
    expect(fetchMock).toHaveBeenCalledWith(
      "/api/leads/7/status",
      expect.objectContaining({
        method: "PATCH",
        body: JSON.stringify({ leadStatusId: 3 }),
      }),
    );
  });

  it("prefixes URLs with NEXT_PUBLIC_API_BASE_URL when set", async () => {
    vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.example.com");
    vi.resetModules();
    const { api } = await import("./api");
    const fetchMock = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValue(makeResponse(200, []));

    await api.getLeads();

    expect(fetchMock).toHaveBeenCalledWith(
      "https://api.example.com/api/leads",
      expect.any(Object),
    );
  });

  it("throws on a non-2xx response", async () => {
    const { api } = await import("./api");
    vi.spyOn(globalThis, "fetch").mockResolvedValue(makeResponse(500, undefined));

    await expect(api.getLeads()).rejects.toThrow();
  });
});
