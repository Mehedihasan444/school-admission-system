import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { render, screen } from "@testing-library/react"
import { describe, expect, it, vi } from "vitest"

import * as dashboardApi from "@/features/dashboard/api/dashboardApi"
import { DashboardPanel } from "@/features/dashboard/components/DashboardPanel"
import type { Dashboard } from "@/features/dashboard/model/types"
import { messages } from "@/shared/i18n/messages.bn"

const dashboard: Dashboard = {
  classCount: 3,
  teacherCount: 2,
  studentCount: 40,
  totalSeats: 120,
  confirmedSeats: 41,
  attendanceToday: { present: 7, late: 1, absent: 2 },
  fees: { collected: 1500, outstanding: 60000 },
}

function renderPanel(data: Dashboard) {
  vi.spyOn(dashboardApi, "getDashboard").mockResolvedValue(data)
  render(
    <QueryClientProvider client={new QueryClient()}>
      <DashboardPanel />
    </QueryClientProvider>
  )
}

describe("DashboardPanel", () => {
  it("counts late students as attending", async () => {
    renderPanel(dashboard)

    expect(await screen.findByText("৮০%")).toBeInTheDocument()
    expect(screen.getByText("৳৬০,০০০")).toBeInTheDocument()
  })

  it("does not show a rate before attendance is marked", async () => {
    renderPanel({
      ...dashboard,
      attendanceToday: { present: 0, late: 0, absent: 0 },
    })

    expect(
      await screen.findByText(messages.dashboard.notMarked)
    ).toBeInTheDocument()
    expect(screen.queryByText(/%/)).not.toBeInTheDocument()
  })
})
