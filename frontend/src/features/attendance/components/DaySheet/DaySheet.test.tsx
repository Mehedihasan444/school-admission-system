import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { fireEvent, render, screen } from "@testing-library/react"
import { describe, expect, it, vi } from "vitest"

import * as attendanceApi from "@/features/attendance/api/attendanceApi"
import { DaySheet } from "@/features/attendance/components/DaySheet"
import { messages } from "@/shared/i18n/messages.bn"

const { attendance, profile } = messages

describe("DaySheet", () => {
  it("fills in the unmarked students and sends only changes", async () => {
    const mark = vi.spyOn(attendanceApi, "markAttendance").mockResolvedValue()
    render(
      <QueryClientProvider client={new QueryClient()}>
        <DaySheet
          sectionId="a"
          date="2026-12-22"
          rows={[
            { studentId: "s-1", fullName: "Rahim", status: null },
            { studentId: "s-2", fullName: "Salma", status: null },
            { studentId: "s-3", fullName: "Tania", status: "LATE" },
          ]}
        />
      </QueryClientProvider>
    )
    expect(screen.getByText(profile.save)).toBeDisabled()

    fireEvent.click(screen.getAllByLabelText(attendance.status.ABSENT)[0])
    fireEvent.click(screen.getByText(attendance.markRestPresent))
    fireEvent.click(screen.getByText(profile.save))

    expect(await screen.findByText(attendance.saved)).toBeInTheDocument()
    expect(mark).toHaveBeenCalledWith("a", "2026-12-22", [
      { studentId: "s-1", status: "ABSENT" },
      { studentId: "s-2", status: "PRESENT" },
    ])
  })
})
