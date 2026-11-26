import { describe, expect, it } from "vitest"

import {
  getNameError,
  getPhoneError,
  normalizePhone,
} from "@/shared/lib/profileValidation"
import { messages } from "@/shared/i18n/messages.bn"

describe("profile validation", () => {
  it.each(["", "01712345678", " 01712345678 ", "০১৭১২৩৪৫৬৭৮"])(
    "accepts phone %j",
    (value) => expect(getPhoneError(value)).toBeUndefined()
  )

  it.each(["123", "01212345678", "+8801712345678"])(
    "rejects phone %j",
    (value) => expect(getPhoneError(value)).toBe(messages.profile.phoneInvalid)
  )

  it("sends Latin digits", () => {
    expect(normalizePhone("০১৭১২৩৪৫৬৭৮")).toBe("01712345678")
  })

  it("requires a name", () => {
    expect(getNameError("  ")).toBe(messages.profile.nameRequired)
    expect(getNameError("Rahim")).toBeUndefined()
  })
})
