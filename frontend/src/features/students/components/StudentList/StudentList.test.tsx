import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import {
  fireEvent,
  render,
  screen,
  waitFor,
  within,
} from "@testing-library/react"
import { beforeEach, describe, expect, it, vi } from "vitest"

import * as classesApi from "@/features/classes/api/classesApi"
import * as studentsApi from "@/features/students/api/studentsApi"
import { StudentList } from "@/features/students/components/StudentList"
import type { Student } from "@/features/students/model/types"
import { messages } from "@/shared/i18n/messages.bn"

const student: Student = {
  id: "s-1",
  studentId: "20152691234567890",
  fullName: "Rahim Uddin",
  email: "rahim@example.com",
  dateOfBirth: null,
  guardianName: null,
  guardianPhone: null,
  address: null,
  admittedAt: "2026-12-22T00:00:00Z",
  classes: [{ id: "c-1", name: "Class 6", section: "A" }],
}

const listStudents = vi.spyOn(studentsApi, "listStudents")
const updateStudent = vi.spyOn(studentsApi, "updateStudent")

function renderList(canEdit = false): void {
  render(
    <QueryClientProvider
      client={
        new QueryClient({ defaultOptions: { queries: { retry: false } } })
      }
    >
      <StudentList canEdit={canEdit} />
    </QueryClientProvider>
  )
}

const editButton = `${messages.profile.edit}: ${student.fullName}`

describe("StudentList", () => {
  beforeEach(() => {
    vi.spyOn(classesApi, "listClasses").mockResolvedValue([])
    updateStudent.mockReset().mockResolvedValue(student)
    listStudents.mockReset().mockResolvedValue({
      items: [student],
      total: 45,
      page: 1,
      pageSize: 20,
    })
  })

  it("lists students without edit buttons for readers", async () => {
    renderList()

    expect(await screen.findByText("Rahim Uddin")).toBeInTheDocument()
    expect(screen.getByText("Class 6 (A)")).toBeInTheDocument()
    expect(
      screen.queryByRole("button", { name: editButton })
    ).not.toBeInTheDocument()
  })

  it("returns to the first page when the search changes", async () => {
    renderList()
    fireEvent.click(await screen.findByText(messages.list.next))
    await waitFor(() =>
      expect(listStudents).toHaveBeenLastCalledWith(
        expect.objectContaining({ page: 2 })
      )
    )

    fireEvent.change(screen.getByLabelText(messages.students.search), {
      target: { value: "salma" },
    })

    await waitFor(() =>
      expect(listStudents).toHaveBeenLastCalledWith({
        search: "salma",
        classId: "",
        page: 1,
      })
    )
  })

  it("checks the phone number, then saves it with Latin digits", async () => {
    renderList(true)
    fireEvent.click(await screen.findByRole("button", { name: editButton }))
    const dialog = within(await screen.findByRole("dialog"))
    const phone = dialog.getByLabelText(messages.students.guardianPhone)

    fireEvent.change(phone, { target: { value: "১২৩" } })
    fireEvent.click(dialog.getByText(messages.profile.save))
    expect(dialog.getByText(messages.profile.phoneInvalid)).toBeInTheDocument()
    expect(updateStudent).not.toHaveBeenCalled()

    fireEvent.change(phone, { target: { value: "০১৭১২৩৪৫৬৭৮" } })
    fireEvent.click(dialog.getByText(messages.profile.save))

    await waitFor(() =>
      expect(screen.queryByRole("dialog")).not.toBeInTheDocument()
    )
    expect(updateStudent).toHaveBeenCalledWith(
      "s-1",
      expect.objectContaining({
        guardianPhone: "01712345678",
        dateOfBirth: null,
      })
    )
  })
})
