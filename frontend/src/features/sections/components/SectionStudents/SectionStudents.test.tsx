import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { fireEvent, render, screen, waitFor } from "@testing-library/react"
import { describe, expect, it, vi } from "vitest"

import * as sectionsApi from "@/features/sections/api/sectionsApi"
import { SectionStudents } from "@/features/sections/components/SectionStudents"
import { ApiError } from "@/shared/api/ApiError"
import { messages } from "@/shared/i18n/messages.bn"

describe("SectionStudents", () => {
  it("moves a student to another section and shows a refusal", async () => {
    vi.spyOn(sectionsApi, "listSections").mockResolvedValue([
      { id: "a", classId: "c-1", name: "A", studentCount: 1 },
      { id: "b", classId: "c-1", name: "B", studentCount: 0 },
    ])
    vi.spyOn(sectionsApi, "listClassStudents").mockResolvedValue([
      { id: "s-1", fullName: "Rahim", studentId: "1", sectionId: "a" },
    ])
    const change = vi
      .spyOn(sectionsApi, "changeSection")
      .mockRejectedValue(new ApiError(409, "STUDENT_NOT_IN_CLASS", ""))
    render(
      <QueryClientProvider client={new QueryClient()}>
        <SectionStudents classId="c-1" />
      </QueryClientProvider>
    )

    const select = await screen.findByLabelText(
      `${messages.sections.name}: Rahim`
    )
    await waitFor(() => expect(select).toHaveValue("a"))
    fireEvent.change(select, { target: { value: "b" } })

    expect(
      await screen.findByText(messages.errors.studentNotInClass)
    ).toBeInTheDocument()
    expect(change.mock.calls[0][0]).toEqual({
      studentId: "s-1",
      from: "a",
      to: "b",
    })
  })
})
