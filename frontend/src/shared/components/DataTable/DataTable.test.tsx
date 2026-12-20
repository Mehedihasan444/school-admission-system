import { render, screen, within } from "@testing-library/react"
import { describe, expect, it } from "vitest"

import { DataTable } from "@/shared/components/DataTable"

describe("DataTable", () => {
  it("labels the values that lose their header on phones", () => {
    render(
      <DataTable
        columns={[
          { header: "Name", cell: ({ name }) => name },
          { header: "Phone", cell: ({ phone }) => phone },
          { header: "Edit", isAction: true, cell: () => <button>Edit</button> },
        ]}
        rows={[{ name: "Rahim", phone: "017" }]}
        getKey={({ name }) => name}
      />
    )

    const row = screen.getAllByRole("row")[1]
    const [name, phone, action] = within(row).getAllByRole("cell")
    expect(name).not.toHaveAttribute("data-label")
    expect(phone).toHaveAttribute("data-label", "Phone")
    expect(action).not.toHaveAttribute("data-label")
  })
})
