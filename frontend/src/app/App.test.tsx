import {
  cleanup,
  fireEvent,
  render,
  screen,
  waitFor,
  within,
} from "@testing-library/react"
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest"

import { App } from "@/app/App"
import { AppProviders } from "@/app/AppProviders"
import { setSession, type UserRole } from "@/shared/api/session"
import { messages } from "@/shared/i18n/messages.bn"

const fetchMock = vi.fn<typeof fetch>()

function json(status: number, body: unknown): Response {
  return new Response(JSON.stringify(body), {
    status,
    headers: { "content-type": "application/json" },
  })
}

function sessionBody(role: UserRole) {
  return {
    accessToken: "token",
    expiresAt: "2027-01-01T00:00:00Z",
    user: {
      id: "u-1",
      fullName: "Rahim Uddin",
      email: "rahim@example.com",
      role,
      studentId: role === "STUDENT" ? "20152691234567890" : null,
    },
  }
}

function respond(routes: Record<string, () => Response>): void {
  fetchMock.mockImplementation((url) => {
    const route = routes[new URL(String(url)).pathname]
    return Promise.resolve(route ? route() : json(200, []))
  })
}

function renderApp(): void {
  render(
    <AppProviders>
      <App />
    </AppProviders>
  )
}

const signedOut = () => json(401, { error: { code: "UNAUTHENTICATED" } })

describe("App", () => {
  beforeEach(() => {
    vi.stubGlobal("fetch", fetchMock)
    // Newer browsers return a promise here.
    vi.stubGlobal("scrollTo", vi.fn().mockResolvedValue(undefined))
    window.history.replaceState(null, "", "/")
  })

  afterEach(() => {
    cleanup()
    vi.unstubAllGlobals()
    setSession(null)
  })

  it("signs a student in and shows their applications", async () => {
    respond({
      "/auth/refresh": signedOut,
      "/auth/login": () => json(200, sessionBody("STUDENT")),
    })
    renderApp()

    fireEvent.change(await screen.findByLabelText(messages.auth.emailLabel), {
      target: { value: "rahim@example.com" },
    })
    fireEvent.change(screen.getByLabelText(messages.auth.passwordLabel), {
      target: { value: "long-enough" },
    })
    fireEvent.click(screen.getByRole("button", { name: messages.auth.login }))

    expect(
      await screen.findByRole("heading", { name: messages.holds.heading })
    ).toBeInTheDocument()
    expect(
      screen.queryByText(messages.createClass.heading)
    ).not.toBeInTheDocument()
  })

  it("shows why signing in failed", async () => {
    respond({
      "/auth/refresh": signedOut,
      "/auth/login": () =>
        json(401, { error: { code: "INVALID_CREDENTIALS" } }),
    })
    renderApp()

    fireEvent.change(await screen.findByLabelText(messages.auth.emailLabel), {
      target: { value: "rahim@example.com" },
    })
    fireEvent.change(screen.getByLabelText(messages.auth.passwordLabel), {
      target: { value: "wrong" },
    })
    fireEvent.click(screen.getByRole("button", { name: messages.auth.login }))

    expect(
      await screen.findByText(messages.errors.invalidCredentials)
    ).toBeInTheDocument()
  })

  it("checks the registration form before sending it", async () => {
    respond({ "/auth/refresh": signedOut })
    renderApp()

    fireEvent.click(await screen.findByText(messages.auth.switchToRegister))
    fireEvent.click(
      screen.getByRole("button", { name: messages.auth.register })
    )

    expect(screen.getByText(messages.auth.studentIdInvalid)).toBeInTheDocument()
    expect(screen.getByText(messages.auth.emailInvalid)).toBeInTheDocument()
  })

  it("restores an admin session and offers the admin forms", async () => {
    respond({
      "/auth/refresh": () => json(200, sessionBody("ADMIN")),
      "/dashboard": () =>
        json(200, {
          classCount: 0,
          teacherCount: 0,
          studentCount: 0,
          totalSeats: 0,
          confirmedSeats: 0,
          attendanceToday: { present: 0, late: 0, absent: 0 },
          fees: { collected: 0, outstanding: 0 },
        }),
    })
    renderApp()

    expect(
      await screen.findByText(messages.dashboard.heading)
    ).toBeInTheDocument()
    fireEvent.click(screen.getByRole("link", { name: messages.tabs.classes }))
    expect(
      await screen.findByText(messages.createClass.heading)
    ).toBeInTheDocument()
    expect(
      screen.getByRole("link", { name: messages.tabs.teachers })
    ).toBeInTheDocument()
  })

  it("opens the page in the address after a reload", async () => {
    window.history.replaceState(null, "", "/routine")
    respond({ "/auth/refresh": () => json(200, sessionBody("TEACHER")) })
    renderApp()

    expect(
      await screen.findByRole("heading", { name: messages.tabs.routine })
    ).toBeInTheDocument()
    expect(
      screen.getByRole("link", { name: messages.tabs.routine })
    ).toHaveAttribute("aria-current", "page")
  })

  it("sends people away from pages their role does not have", async () => {
    window.history.replaceState(null, "", "/fees")
    respond({ "/auth/refresh": () => json(200, sessionBody("TEACHER")) })
    renderApp()

    await screen.findByRole("heading", { level: 1 })
    expect(window.location.pathname).toBe("/notices")
  })

  it("keeps an admitted student on their page after a reload", async () => {
    window.history.replaceState(null, "", "/results")
    respond({
      "/auth/refresh": () => json(200, sessionBody("STUDENT")),
      "/me/holds": () =>
        json(200, [
          {
            holdId: "h-1",
            classId: "c-1",
            className: "Class 1",
            status: "CONFIRMED",
            expiresAt: "2026-11-01T04:10:00Z",
          },
        ]),
    })
    renderApp()

    expect(
      await screen.findByRole("heading", { name: messages.tabs.results })
    ).toBeInTheDocument()
    expect(window.location.pathname).toBe("/results")
  })

  it("closes the mobile menu once a page is chosen", async () => {
    respond({ "/auth/refresh": () => json(200, sessionBody("TEACHER")) })
    renderApp()

    fireEvent.click(
      await screen.findByRole("button", { name: messages.layout.openMenu })
    )
    const menu = await screen.findByRole("dialog")
    fireEvent.click(
      within(menu).getByRole("link", { name: messages.tabs.students })
    )

    await waitFor(() =>
      expect(screen.queryByRole("dialog")).not.toBeInTheDocument()
    )
    expect(window.location.pathname).toBe("/students")
  })

  it("returns to the login page after signing out", async () => {
    respond({
      "/auth/refresh": () => json(200, sessionBody("TEACHER")),
      "/auth/logout": () => new Response(null, { status: 204 }),
    })
    renderApp()

    fireEvent.click(
      await screen.findByRole("button", { name: messages.auth.logout })
    )

    expect(
      await screen.findByRole("heading", { name: messages.auth.loginHeading })
    ).toBeInTheDocument()
  })
})
