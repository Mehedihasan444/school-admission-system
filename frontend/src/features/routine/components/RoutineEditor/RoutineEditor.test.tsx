import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { fireEvent, render, screen } from "@testing-library/react"
import { beforeEach, describe, expect, it, vi } from "vitest"

import * as routineApi from "@/features/routine/api/routineApi"
import { RoutineEditor } from "@/features/routine/components/RoutineEditor"
import * as sectionsApi from "@/features/sections/api/sectionsApi"
import * as subjectsApi from "@/features/subjects/api/subjectsApi"
import { ApiError } from "@/shared/api/ApiError"
import { messages } from "@/shared/i18n/messages.bn"

function renderEditor() {
  render(
    <QueryClientProvider client={new QueryClient()}>
      <RoutineEditor classId="c-1" />
    </QueryClientProvider>
  )
}

function fill(label: string, value: string) {
  fireEvent.change(screen.getByLabelText(label), { target: { value } })
}

describe("RoutineEditor", () => {
  beforeEach(() => {
    vi.spyOn(sectionsApi, "listSections").mockResolvedValue([
      { id: "a", classId: "c-1", name: "A", studentCount: 0 },
    ])
    vi.spyOn(subjectsApi, "listSubjects").mockResolvedValue([
      {
        id: "math",
        classId: "c-1",
        name: "Math",
        teacherId: "t-1",
        teacherName: "Karim",
      },
    ])
    vi.spyOn(routineApi, "getSectionRoutine").mockResolvedValue([])
  })

  it("asks for a section first", async () => {
    vi.spyOn(sectionsApi, "listSections").mockResolvedValue([])
    renderEditor()

    expect(
      await screen.findByText(messages.routine.noSections)
    ).toBeInTheDocument()
  })

  it("adds a period and explains a clash", async () => {
    const add = vi
      .spyOn(routineApi, "addPeriod")
      .mockRejectedValue(new ApiError(409, "TEACHER_BUSY", ""))
    renderEditor()
    await screen.findByRole("option", { name: "Math" })

    fireEvent.click(screen.getByText(messages.routine.add))
    expect(
      screen.getByText(messages.routine.subjectRequired)
    ).toBeInTheDocument()
    expect(add).not.toHaveBeenCalled()

    fill(messages.routine.day, "MONDAY")
    fill(messages.subjects.name, "math")
    fill(messages.routine.startsAt, "09:00")
    fill(messages.routine.endsAt, "09:45")
    fireEvent.click(screen.getByText(messages.routine.add))

    expect(
      await screen.findByText(messages.errors.teacherBusy)
    ).toBeInTheDocument()
    expect(add).toHaveBeenCalledWith("a", {
      day: "MONDAY",
      subjectId: "math",
      startsAt: "09:00:00",
      endsAt: "09:45:00",
    })
  })
})
