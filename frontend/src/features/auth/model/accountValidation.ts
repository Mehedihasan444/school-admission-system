import { messages } from "@/shared/i18n/messages.bn"

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+$/
const MIN_PASSWORD_LENGTH = 8
const MAX_PASSWORD_LENGTH = 128

export interface AccountInput {
  fullName: string
  email: string
  password: string
}

export type FieldErrors<T> = Partial<Record<keyof T, string>>

export function isValidEmail(value: string): boolean {
  return EMAIL_PATTERN.test(value.trim())
}

export function validateAccount(
  input: AccountInput
): FieldErrors<AccountInput> {
  const errors: FieldErrors<AccountInput> = {}
  if (input.fullName.trim().length === 0) {
    errors.fullName = messages.auth.fullNameRequired
  }
  if (!isValidEmail(input.email)) {
    errors.email = messages.auth.emailInvalid
  }
  if (
    input.password.length < MIN_PASSWORD_LENGTH ||
    input.password.length > MAX_PASSWORD_LENGTH
  ) {
    errors.password = messages.auth.passwordInvalid
  }
  return errors
}
