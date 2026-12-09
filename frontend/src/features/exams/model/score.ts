import { normalizeBanglaDigits } from "@/shared/lib/format"

const SCORE_PATTERN = /^\d{1,4}(\.\d{1,2})?$/

/** Returns null when the text is not a score between 0 and the full marks. */
export function parseScore(text: string, fullMarks: number): number | null {
  const normalized = normalizeBanglaDigits(text.trim())
  if (!SCORE_PATTERN.test(normalized)) {
    return null
  }
  const score = Number(normalized)
  return score <= fullMarks ? score : null
}
