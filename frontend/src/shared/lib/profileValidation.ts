import { messages } from "@/shared/i18n/messages.bn"
import { normalizeBanglaDigits } from "@/shared/lib/format"

const MOBILE_PATTERN = /^01[3-9]\d{8}$/

export function normalizePhone(value: string): string {
  return normalizeBanglaDigits(value.trim())
}

export function getNameError(value: string): string | undefined {
  return value.trim().length === 0 ? messages.profile.nameRequired : undefined
}

export function getPhoneError(value: string): string | undefined {
  const phone = normalizePhone(value)
  return phone === "" || MOBILE_PATTERN.test(phone)
    ? undefined
    : messages.profile.phoneInvalid
}
