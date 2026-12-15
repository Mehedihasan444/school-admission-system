import { describe, expect, it } from "vitest"

import { parseAmount } from "@/features/fees/model/amount"

describe("parseAmount", () => {
  it.each([
    ["1500", 1500],
    ["১,৫০০.৫০", 1500.5],
    ["1000000", 1000000],
  ])("reads %s", (text, amount) => {
    expect(parseAmount(text)).toBe(amount)
  })

  it.each(["", "0", "-5", "10.001", "1000001", "abc"])("rejects %s", (text) => {
    expect(parseAmount(text)).toBeNull()
  })
})
