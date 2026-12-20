import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { fireEvent, render, screen, waitFor } from "@testing-library/react"
import { beforeEach, describe, expect, it, vi } from "vitest"

import * as routineApi from "@/features/routine/api/routineApi"
import { RoutineEditor } from "@/features/routine/components/RoutineEditor"
import type { Period } from "@/features/routine/model/types"
import * as subjectsApi from "@/features/subjects/api/subjectsApi"
import { ApiError } from "@/shared/api/ApiError"
import { messages } from "@/shared/i18n/messages.bn"

function renderEditor() {
  render(
    <QueryClientProvider client={new QueryClient()}>
      <RoutineEditor classId="c-1" sectionId="a" />
    </QueryClientProvider>
  )
}

function fill(label: string, value: string) {
  fireEvent.change(screen.getByLabelText(label), { target: { value } })
}

describe("RoutineEditor", () => {
  beforeEach(() => {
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

  it("adds a period and explains a clash", async () => {
    const add = vi
      .spyOn(routineApi, "addPeriod")
      .mockRejectedValue(new ApiError(409, "TEACHER_BUSY", ""))
    renderEditor()
    fireEvent.click(screen.getByText(messages.routine.add))
    await screen.findByRole("option", { name: "Math" })

    fireEvent.click(screen.getByText(messages.profile.save))
    expect(
      screen.getByText(messages.routine.subjectRequired)
    ).toBeInTheDocument()
    expect(add).not.toHaveBeenCalled()

    fill(messages.routine.day, "MONDAY")
    fill(messages.subjects.name, "math")
    fill(messages.routine.startsAt, "09:00")
    fill(messages.routine.endsAt, "09:45")
    fireEvent.click(screen.getByText(messages.profile.save))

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

  it("starts the next period where the last one ended", async () => {
    vi.spyOn(routineApi, "addPeriod").mockResolvedValue({} as Period)
    renderEditor()
    fireEvent.click(screen.getByText(messages.routine.add))
    const dialog = await screen.findByRole("dialog")
    await screen.findByRole("option", { name: "Math" })
    fill(messages.routine.day, "MONDAY")
    fill(messages.subjects.name, "math")
    fill(messages.routine.startsAt, "09:00")
    fill(messages.routine.endsAt, "09:45")
    fireEvent.click(screen.getByText(messages.profile.save))
    await waitFor(() => expect(dialog).not.toBeInTheDocument())

    fireEvent.click(screen.getByText(messages.routine.add))

    expect(await screen.findByLabelText(messages.routine.day)).toHaveValue(
      "MONDAY"
    )
    expect(screen.getByLabelText(messages.routine.startsAt)).toHaveValue(
      "09:45"
    )
  })
})
