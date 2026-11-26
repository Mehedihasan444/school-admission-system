import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { fireEvent, render, screen, waitFor } from "@testing-library/react"
import { describe, expect, it, vi } from "vitest"

import * as teachersApi from "@/features/teachers/api/teachersApi"
import { TeacherList } from "@/features/teachers/components/TeacherList"
import { messages } from "@/shared/i18n/messages.bn"

const teacher = {
  id: "t-1",
  fullName: "Karim Ahmed",
  email: "karim@school.test",
  phone: null,
  subject: null,
  joinedOn: null,
}

describe("TeacherList", () => {
  it("saves an edited teacher", async () => {
    vi.spyOn(teachersApi, "listTeachers").mockResolvedValue({
      items: [teacher],
      total: 1,
      page: 1,
      pageSize: 20,
    })
    const update = vi
      .spyOn(teachersApi, "updateTeacher")
      .mockResolvedValue(teacher)
    render(
      <QueryClientProvider client={new QueryClient()}>
        <TeacherList />
      </QueryClientProvider>
    )

    fireEvent.click(
      await screen.findByRole("button", {
        name: `${messages.profile.edit}: Karim Ahmed`,
      })
    )
    const dialog = await screen.findByRole("dialog")
    fireEvent.change(
      screen.getByLabelText(messages.teachers.subject, { selector: "input" }),
      { target: { value: "Physics" } }
    )
    fireEvent.click(screen.getByText(messages.profile.save))

    await waitFor(() => expect(dialog).not.toBeInTheDocument())
    expect(update).toHaveBeenCalledWith("t-1", {
      fullName: "Karim Ahmed",
      phone: "",
      subject: "Physics",
      joinedOn: null,
    })
  })
})
