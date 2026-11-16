import { afterEach, beforeEach, describe, expect, it, vi } from "vitest"

import { api, refreshSession } from "@/shared/api/httpClient"
import { getSession, setSession, type Session } from "@/shared/api/session"

function sessionFor(id: string, accessToken: string): Session {
  return {
    accessToken,
    expiresAt: "2027-01-01T00:00:00Z",
    user: {
      id,
      fullName: "Rahim Uddin",
      email: "rahim@example.com",
      role: "STUDENT",
      studentId: "20152691234567890",
    },
  }
}

function json(status: number, body: unknown): Response {
  return new Response(JSON.stringify(body), {
    status,
    headers: { "content-type": "application/json" },
  })
}

const expired = () => json(401, { error: { code: "UNAUTHENTICATED" } })
const fetchMock = vi.fn<typeof fetch>()

function pathsCalled(): string[] {
  return fetchMock.mock.calls.map(([url]) => new URL(String(url)).pathname)
}

describe("api", () => {
  beforeEach(() => {
    fetchMock.mockReset()
    vi.stubGlobal("fetch", fetchMock)
    setSession(sessionFor("u-1", "old"))
  })

  afterEach(() => {
    vi.unstubAllGlobals()
    setSession(null)
  })

  it("refreshes an expired session and repeats the request", async () => {
    fetchMock
      .mockResolvedValueOnce(expired())
      .mockResolvedValueOnce(json(200, sessionFor("u-1", "new")))
      .mockResolvedValueOnce(json(200, ["hold"]))

    await expect(api("/me/holds")).resolves.toEqual(["hold"])

    expect(pathsCalled()).toEqual(["/me/holds", "/auth/refresh", "/me/holds"])
    expect(fetchMock.mock.calls[2]?.[1]?.headers).toMatchObject({
      Authorization: "Bearer new",
    })
  })

  it("signs out when the refresh is refused", async () => {
    fetchMock.mockImplementation(() => Promise.resolve(expired()))

    await expect(api("/me/holds")).rejects.toMatchObject({
      code: "UNAUTHENTICATED",
    })
    expect(getSession()).toBeNull()
  })

  it("stays signed in when the refresh cannot reach the server", async () => {
    fetchMock
      .mockResolvedValueOnce(expired())
      .mockRejectedValueOnce(new TypeError("offline"))

    await expect(api("/me/holds")).rejects.toMatchObject({ code: "NETWORK" })
    expect(getSession()).not.toBeNull()
  })

  it("does not repeat the request as another user", async () => {
    fetchMock
      .mockResolvedValueOnce(expired())
      .mockResolvedValueOnce(json(200, sessionFor("u-2", "other")))

    await expect(api("/classes/c-1/holds")).rejects.toMatchObject({
      code: "UNAUTHENTICATED",
    })
    expect(pathsCalled()).toEqual(["/classes/c-1/holds", "/auth/refresh"])
  })

  it("shares one refresh between parallel callers", async () => {
    fetchMock.mockResolvedValueOnce(json(200, sessionFor("u-1", "new")))

    await Promise.all([refreshSession(), refreshSession()])

    expect(fetchMock).toHaveBeenCalledTimes(1)
  })
})
