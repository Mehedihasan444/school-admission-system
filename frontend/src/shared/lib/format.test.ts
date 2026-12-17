import { describe, expect, it } from "vitest"

import {
  formatExpiryTime,
  formatNumberBn,
  formatRemaining,
  normalizeBanglaDigits,
  formatAmount,
  formatTimeBn,
  formatTimeRangeBn,
} from "@/shared/lib/format"

describe("normalizeBanglaDigits", () => {
  it("converts Bangla digits to Latin digits", () => {
    expect(normalizeBanglaDigits("২০১৫২৬৯১২৩৪৫৬৭৮৯০")).toBe("20152691234567890")
  })

  it("leaves Latin digits unchanged", () => {
    expect(normalizeBanglaDigits("20152691234567890")).toBe("20152691234567890")
  })

  it("mixes Bangla and Latin digits", () => {
    expect(normalizeBanglaDigits("২০১৫abc")).toBe("2015abc")
  })

  it("returns empty string for empty input", () => {
    expect(normalizeBanglaDigits("")).toBe("")
  })
})

describe("formatNumberBn", () => {
  it("formats small numbers with Bangla digits", () => {
    expect(formatNumberBn(5)).toBe("৫")
  })

  it("formats large numbers with Bangla digits", () => {
    expect(formatNumberBn(120)).toBe("১২০")
  })

  it("formats zero", () => {
    expect(formatNumberBn(0)).toBe("০")
  })
})

describe("formatRemaining", () => {
  it("formats mm:ss with Bangla digits", () => {
    expect(formatRemaining(65000)).toBe("১:০৫")
  })

  it("formats zero seconds", () => {
    expect(formatRemaining(0)).toBe("০:০০")
  })

  it("clamps negative values to zero", () => {
    expect(formatRemaining(-5000)).toBe("০:০০")
  })

  it("formats under a minute", () => {
    expect(formatRemaining(30000)).toBe("০:৩০")
  })
})

describe("formatExpiryTime", () => {
  it("returns time in bn-BD with Asia/Dhaka timezone", () => {
    const result = formatExpiryTime("2026-11-09T13:03:25Z")
    // Should contain Bangla digits
    expect(result).toMatch(/[০-৯]/)
  })

  it("adds the date when it is not today", () => {
    expect(formatExpiryTime("2020-11-09T13:03:25Z")).toBe(
      "৯ নভেম্বর, ২০২০, সন্ধ্যা ৭:০৩"
    )
  })

  it("handles invalid dates gracefully", () => {
    expect(formatExpiryTime("invalid")).toBe("invalid")
  })
})

describe("formatTimeBn", () => {
  it.each([
    ["00:05:00", "রাত ১২:০৫"],
    ["09:30:00", "সকাল ৯:৩০"],
    ["12:00:00", "দুপুর ১২:০০"],
    ["15:15:00", "বিকাল ৩:১৫"],
  ])("says %s as %s", (value, expected) => {
    expect(formatTimeBn(value)).toBe(expected)
  })

  it("names the part of the day once in a range", () => {
    expect(formatTimeRangeBn("09:00:00", "09:45:00")).toBe("সকাল ৯:০০–৯:৪৫")
    expect(formatTimeRangeBn("11:30:00", "12:15:00")).toBe(
      "সকাল ১১:৩০–দুপুর ১২:১৫"
    )
  })
})

describe("formatAmount", () => {
  it("uses Bangla digits", () => {
    expect(formatAmount(1500)).toBe("৳১,৫০০")
    expect(formatAmount(1500.5)).toBe("৳১,৫০০.৫০")
  })
})
