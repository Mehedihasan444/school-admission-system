import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { fireEvent, render, screen, waitFor } from "@testing-library/react"
import { describe, expect, it, vi } from "vitest"

import * as feesApi from "@/features/fees/api/feesApi"
import { FeePayments } from "@/features/fees/components/FeePayments"
import { ApiError } from "@/shared/api/ApiError"
import { messages } from "@/shared/i18n/messages.bn"

describe("FeePayments", () => {
  it("records a payment, voids another and shows a refusal", async () => {
    vi.spyOn(feesApi, "listFeeStudents").mockResolvedValue([
      {
        studentId: "s-1",
        fullName: "Rahim",
        studentNumber: "1",
        payment: null,
      },
      {
        studentId: "s-2",
        fullName: "Salma",
        studentNumber: "2",
        payment: { receiptNo: 7, paidAt: "2026-12-22T00:00:00Z" },
      },
    ])
    const record = vi
      .spyOn(feesApi, "recordPayment")
      .mockRejectedValue(new ApiError(409, "FEE_ALREADY_PAID", ""))
    const voidPayment = vi.spyOn(feesApi, "voidPayment").mockResolvedValue()
    render(
      <QueryClientProvider client={new QueryClient()}>
        <FeePayments feeId="f-1" />
      </QueryClientProvider>
    )

    fireEvent.click(
      await screen.findByLabelText(`${messages.fees.receive}: Rahim`)
    )
    expect(
      await screen.findByText(messages.errors.feeAlreadyPaid)
    ).toBeInTheDocument()
    expect(record).toHaveBeenCalledWith("f-1", "s-1")

    fireEvent.click(screen.getByLabelText(`${messages.fees.void}: Salma`))
    await waitFor(() => expect(voidPayment.mock.calls[0]?.[0]).toBe(7))
  })
})
