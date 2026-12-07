import { getServerNow } from "@/shared/api/serverClock"

const DHAKA_OFFSET_MS = 6 * 60 * 60 * 1000

/** Today in Dhaka as `2026-12-22`. */
export function getSchoolToday(): string {
  return new Date(getServerNow() + DHAKA_OFFSET_MS).toISOString().slice(0, 10)
}
