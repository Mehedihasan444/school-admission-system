/** Bangladesh has no daylight saving time. */
export const DHAKA_OFFSET_MS = 6 * 60 * 60 * 1000
const BANGLA_DIGITS = "০১২৩৪৫৬৭৮৯"
const LATIN_DIGITS = "0123456789"

const banglaToLatin = new Map<string, string>()
const latinToBangla = new Map<string, string>()

for (let i = 0; i < 10; i++) {
  banglaToLatin.set(BANGLA_DIGITS[i], LATIN_DIGITS[i])
  latinToBangla.set(LATIN_DIGITS[i], BANGLA_DIGITS[i])
}

/**
 * Normalize Bangla digits (০-৯) to Latin digits (0-9).
 * Used before validation and before sending to the API.
 */
export function normalizeBanglaDigits(input: string): string {
  return input.replace(/[০-৯]/g, (d) => banglaToLatin.get(d) ?? d)
}

/**
 * Format a number with Bangla digits via Intl bn-BD.
 */
export function formatNumberBn(value: number): string {
  return new Intl.NumberFormat("bn-BD").format(value)
}

/**
 * Format a countdown in mm:ss with Bangla digits.
 */
export function formatRemaining(remainingMs: number): string {
  const totalSeconds = Math.max(0, Math.ceil(remainingMs / 1000))
  const minutes = Math.floor(totalSeconds / 60)
  const seconds = totalSeconds % 60
  return `${formatNumberBn(minutes)}:${formatNumberBn(seconds).padStart(2, "০")}`
}

/** Format a timestamp as a Dhaka time, with the date when it is not today. */
export function formatExpiryTime(expiresAt: string): string {
  const date = new Date(expiresAt)
  if (Number.isNaN(date.getTime())) {
    return expiresAt
  }

  const [day, time] = toDhakaIso(date).split("T")
  const [today] = toDhakaIso(new Date()).split("T")
  return day === today
    ? formatTimeBn(time)
    : `${formatDateBn(day)}, ${formatTimeBn(time)}`
}

function toDhakaIso(date: Date): string {
  return new Date(date.getTime() + DHAKA_OFFSET_MS).toISOString()
}

/** Format a calendar date (`2015-03-26`) or a timestamp as a Dhaka date. */
export function formatDateBn(value: string): string {
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) {
    return value
  }
  return new Intl.DateTimeFormat("bn-BD", {
    timeZone: "Asia/Dhaka",
    dateStyle: "long",
  }).format(date)
}

/** Year of a calendar date, without a thousands separator. */
export function formatYearBn(date: string): string {
  return new Intl.NumberFormat("bn-BD", { useGrouping: false }).format(
    Number(date.slice(0, 4))
  )
}

/** Format a calendar date with its day of the week. */
export function formatWeekDateBn(date: string): string {
  return new Intl.DateTimeFormat("bn-BD", {
    timeZone: "Asia/Dhaka",
    dateStyle: "full",
  }).format(new Date(date))
}

const DAY_PARTS = [
  { fromHour: 20, name: "রাত" },
  { fromHour: 18, name: "সন্ধ্যা" },
  { fromHour: 15, name: "বিকাল" },
  { fromHour: 12, name: "দুপুর" },
  { fromHour: 6, name: "সকাল" },
  { fromHour: 4, name: "ভোর" },
  { fromHour: 0, name: "রাত" },
]

function splitTime(value: string): { dayPart: string; clock: string } {
  const [hour, minute] = value.split(":").map(Number)
  const dayPart = DAY_PARTS.find(({ fromHour }) => hour >= fromHour)?.name ?? ""
  return {
    dayPart,
    clock: `${formatNumberBn(hour % 12 || 12)}:${formatNumberBn(minute).padStart(2, "০")}`,
  }
}

/** Format a time of day (`09:30:00`) the way it is said, "সকাল ৯:৩০". */
export function formatTimeBn(value: string): string {
  const { dayPart, clock } = splitTime(value)
  return `${dayPart} ${clock}`
}

/** Names the part of the day once when both times fall in it. */
export function formatTimeRangeBn(startsAt: string, endsAt: string): string {
  const start = splitTime(startsAt)
  const end = splitTime(endsAt)
  return start.dayPart === end.dayPart
    ? `${start.dayPart} ${start.clock}–${end.clock}`
    : `${formatTimeBn(startsAt)}–${formatTimeBn(endsAt)}`
}

/** Format an amount of money in taka. */
export function formatAmount(amount: number): string {
  return `৳${new Intl.NumberFormat("bn-BD", {
    minimumFractionDigits: Number.isInteger(amount) ? 0 : 2,
  }).format(amount)}`
}
