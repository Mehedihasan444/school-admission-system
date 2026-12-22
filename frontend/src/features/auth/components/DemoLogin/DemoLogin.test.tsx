import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import {
  cleanup,
  fireEvent,
  render,
  screen,
  waitFor,
} from "@testing-library/react"
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest"

import { DemoLogin } from "@/features/auth/components/DemoLogin"
import { getSession, setSession } from "@/shared/api/session"
import { messages } from "@/shared/i18n/messages.bn"

const fetchMock = vi.fn<typeof fetch>()

function json(status: number, body: unknown): Response {
  return new Response(JSON.stringify(body), {
    status,
    headers: { "content-type": "application/json" },
  })
}

function renderDemo(roles: string[], signIn: () => Response): void {
  fetchMock.mockImplementation((_url, init) =>
    Promise.resolve(init?.method === "POST" ? signIn() : json(200, roles))
  )
  render(
    <QueryClientProvider client={new QueryClient()}>
      <DemoLogin />
    </QueryClientProvider>
  )
}

const allRoles = ["ADMIN", "TEACHER", "STUDENT"]
const teacherSession = {
  accessToken: "token",
  expiresAt: "2027-01-01T00:00:00Z",
  user: {
    id: "u-1",
    fullName: "Demo Teacher",
    email: "demo.teacher@school.example",
    role: "TEACHER",
    studentId: null,
  },
}

describe("DemoLogin", () => {
  beforeEach(() => vi.stubGlobal("fetch", fetchMock))

  afterEach(() => {
    cleanup()
    setSession(null)
    fetchMock.mockReset()
    vi.unstubAllGlobals()
  })

  it("signs in as the chosen role", async () => {
    renderDemo(allRoles, () => json(200, teacherSession))

    fireEvent.click(
      await screen.findByRole("button", { name: messages.roles.TEACHER })
    )

    await waitFor(() => expect(getSession()?.user.role).toBe("TEACHER"))
    const post = fetchMock.mock.calls.find(([, init]) => init?.method)
    expect(post?.[1]?.body).toBe(JSON.stringify({ role: "TEACHER" }))
  })

  it("stays hidden when the server offers no demo", async () => {
    renderDemo([], () => json(404, {}))

    await waitFor(() => expect(fetchMock).toHaveBeenCalled())
    expect(screen.queryByRole("button")).toBeNull()
  })

  it("explains a failed sign-in", async () => {
    renderDemo(allRoles, () =>
      json(404, { error: { code: "DEMO_NOT_AVAILABLE" } })
    )

    fireEvent.click(
      await screen.findByRole("button", { name: messages.roles.ADMIN })
    )

    expect(
      await screen.findByText(messages.errors.demoNotAvailable)
    ).toBeDefined()
  })
})
