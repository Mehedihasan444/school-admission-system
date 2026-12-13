import { normalizeBanglaDigits } from "@/shared/lib/format"

const MAX_AMOUNT = 1_000_000
const AMOUNT_PATTERN = /^\d{1,7}(\.\d{1,2})?$/

/** Accepts Bangla digits and thousands separators. Returns null when invalid. */
export function parseAmount(text: string): number | null {
  const normalized = normalizeBanglaDigits(text).replace(/[,\s]/g, "")
  if (!AMOUNT_PATTERN.test(normalized)) {
    return null
  }
  const amount = Number(normalized)
  return amount > 0 && amount <= MAX_AMOUNT ? amount : null
}

export function formatAmount(amount: number): string {
  return `৳${new Intl.NumberFormat("bn-BD", {
    minimumFractionDigits: Number.isInteger(amount) ? 0 : 2,
  }).format(amount)}`
}
