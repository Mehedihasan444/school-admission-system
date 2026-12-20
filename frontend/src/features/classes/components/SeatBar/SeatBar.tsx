import type { ClassSummary } from "@/features/classes/model/types"
import { messages } from "@/shared/i18n/messages.bn"

interface SeatBarProps {
  classSummary: ClassSummary
}

/** Confirmed and held seats as shares of all seats in the class. */
export function SeatBar({ classSummary }: SeatBarProps) {
  const { name, totalSeats, confirmedSeats, heldSeats } = classSummary
  const getWidth = (seats: number) =>
    `${totalSeats > 0 ? (seats / totalSeats) * 100 : 0}%`

  return (
    <div
      className="flex h-2 w-full gap-0.5 overflow-hidden rounded-full bg-muted"
      role="progressbar"
      aria-label={`${messages.dashboard.seats}: ${name}`}
      aria-valuenow={confirmedSeats + heldSeats}
      aria-valuemin={0}
      aria-valuemax={totalSeats}
    >
      {confirmedSeats > 0 ? (
        <div
          className="h-full bg-emerald-500 transition-[width] duration-300"
          style={{ width: getWidth(confirmedSeats) }}
        />
      ) : null}
      {heldSeats > 0 ? (
        <div
          className="h-full bg-amber-400 transition-[width] duration-300"
          style={{ width: getWidth(heldSeats) }}
        />
      ) : null}
    </div>
  )
}
