import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { fireEvent, render, screen } from "@testing-library/react"
import { describe, expect, it, vi } from "vitest"

import * as examsApi from "@/features/exams/api/examsApi"
import { MarksForm } from "@/features/exams/components/MarksForm"
import type { Exam } from "@/features/exams/model/types"
import { messages } from "@/shared/i18n/messages.bn"

const exam: Exam = {
  id: "e-1",
  classId: "c-1",
  name: "Half yearly",
  heldOn: "2026-12-01",
  fullMarks: 100,
  isPublished: false,
}
const rows = [
  { studentId: "s-1", fullName: "Rahim", section: "A", score: null },
  { studentId: "s-2", fullName: "Salma", section: "A", score: 60 },
]

function renderForm(isPublished = false) {
  render(
    <QueryClientProvider client={new QueryClient()}>
      <MarksForm exam={{ ...exam, isPublished }} subjectId="math" rows={rows} />
    </QueryClientProvider>
  )
}

const getInput = (name: string) =>
  screen.getByLabelText(`${messages.marks.score}: ${name}`)

describe("MarksForm", () => {
  it("blocks impossible scores and sends only changed ones", async () => {
    const enter = vi.spyOn(examsApi, "enterMarks").mockResolvedValue()
    renderForm()

    fireEvent.change(getInput("Rahim"), { target: { value: "101" } })
    expect(screen.getByText(messages.marks.invalid)).toBeInTheDocument()
    expect(screen.getByText(messages.profile.save)).toBeDisabled()

    fireEvent.change(getInput("Rahim"), { target: { value: "৭২.৫" } })
    fireEvent.click(screen.getByText(messages.profile.save))

    expect(await screen.findByText(messages.marks.saved)).toBeInTheDocument()
    expect(enter).toHaveBeenCalledWith("e-1", "math", [
      { studentId: "s-1", score: 72.5 },
    ])
  })

  it("is read-only once the results are published", () => {
    renderForm(true)

    expect(getInput("Salma")).toBeDisabled()
    expect(screen.queryByText(messages.profile.save)).not.toBeInTheDocument()
  })
})
