import { describe, expect, it } from "vitest"

import { validateAccount } from "@/features/auth/model/accountValidation"
import { messages } from "@/shared/i18n/messages.bn"

const valid = {
  fullName: "Rahim Uddin",
  email: "rahim@example.com",
  password: "long-enough",
}

describe("validateAccount", () => {
  it("accepts a complete account", () => {
    expect(validateAccount(valid)).toEqual({})
  })

  it.each([
    ["fullName", "  ", messages.auth.fullNameRequired],
    ["email", "rahim", messages.auth.emailInvalid],
    ["password", "short", messages.auth.passwordInvalid],
    ["password", "x".repeat(129), messages.auth.passwordInvalid],
  ])("rejects %s %j", (field, value, message) => {
    expect(validateAccount({ ...valid, [field]: value })).toEqual({
      [field]: message,
    })
  })
})
