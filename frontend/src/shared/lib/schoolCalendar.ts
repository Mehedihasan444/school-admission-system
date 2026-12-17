import { getServerNow } from "@/shared/api/serverClock"
import { DHAKA_OFFSET_MS } from "@/shared/lib/format"

/** Today in Dhaka as `2026-12-22`. */
export function getSchoolToday(): string {
  return new Date(getServerNow() + DHAKA_OFFSET_MS).toISOString().slice(0, 10)
}
