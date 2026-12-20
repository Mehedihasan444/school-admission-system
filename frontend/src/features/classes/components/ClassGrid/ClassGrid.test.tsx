import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { fireEvent, render, screen, waitFor } from "@testing-library/react"
import { beforeEach, describe, expect, it, vi } from "vitest"

import { ClassGrid } from "@/features/classes/components/ClassGrid"
import type { ClassSummary } from "@/features/classes/model/types"
import { messages } from "@/shared/i18n/messages.bn"

const { listClassesMock, createClassMock } = vi.hoisted(() => ({
  listClassesMock: vi.fn(),
  createClassMock: vi.fn(),
}))

vi.mock("@/features/classes/api/classesApi", () => ({
  listClasses: listClassesMock,
  createClass: createClassMock,
}))

function renderGrid(
  props: Partial<Parameters<typeof ClassGrid>[0]> = {}
): void {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false } },
  })

  render(
    <QueryClientProvider client={queryClient}>
      <ClassGrid
        applyingClassId={null}
        onApply={() => undefined}
        allHolds={[]}
        {...props}
      />
    </QueryClientProvider>
  )
}

const classSummary: ClassSummary = {
  id: "c-1",
  name: "Class 6 - Morning Shift",
  totalSeats: 40,
  heldSeats: 10,
  confirmedSeats: 5,
  availableSeats: 25,
}

describe("ClassGrid", () => {
  beforeEach(() => {
    listClassesMock.mockClear()
  })

  it("shows loading skeletons", () => {
    listClassesMock.mockResolvedValueOnce([])
    renderGrid()
    expect(screen.getByText(messages.classes.loading)).toBeInTheDocument()
  })

  it("shows empty message when no classes", async () => {
    listClassesMock.mockResolvedValueOnce([])
    renderGrid()
    await screen.findByText(messages.classes.empty)
  })

  it("renders class cards with seat counts", async () => {
    listClassesMock.mockResolvedValueOnce([classSummary])
    renderGrid()
    await screen.findByText("Class 6 - Morning Shift")
    expect(screen.getByText("২৫")).toBeInTheDocument() // availableSeats Bangla
  })

  it("creates a class with seats typed in Bangla digits", async () => {
    listClassesMock.mockResolvedValue([])
    createClassMock.mockResolvedValue(classSummary)
    renderGrid({ onApply: undefined, canCreate: true })

    fireEvent.click(screen.getByText(messages.createClass.heading))
    const dialog = await screen.findByRole("dialog")
    fireEvent.click(screen.getByText(messages.profile.save))
    expect(screen.getByText(messages.createClass.seatsInvalid)).toBeVisible()

    fireEvent.change(screen.getByLabelText(messages.createClass.nameLabel), {
      target: { value: "Class 7" },
    })
    fireEvent.change(screen.getByLabelText(messages.createClass.seatsLabel), {
      target: { value: "১২০" },
    })
    fireEvent.click(screen.getByText(messages.profile.save))

    await waitFor(() => expect(dialog).not.toBeInTheDocument())
    expect(createClassMock).toHaveBeenCalledWith({
      name: "Class 7",
      totalSeats: 120,
    })
  })

  it("sorts classes by their number", async () => {
    listClassesMock.mockResolvedValueOnce([
      { ...classSummary, id: "c-10", name: "Class 10" },
      { ...classSummary, id: "c-9", name: "Class 9" },
    ])
    renderGrid()

    await screen.findByText("Class 9")
    expect(
      screen
        .getAllByRole("heading", { level: 3 })
        .map(({ textContent }) => textContent)
    ).toEqual(["Class 9", "Class 10"])
  })

  it("shows retry button on error", async () => {
    listClassesMock.mockRejectedValueOnce(new Error("fail"))
    renderGrid()
    await screen.findByText(messages.retry)
  })
})
