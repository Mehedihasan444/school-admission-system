import { X } from "lucide-react"

import { Button } from "@/components/ui/button"
import { WEEK_DAYS, type Period } from "@/features/routine/model/types"
import { ListCard } from "@/shared/components/ListCard"
import { messages } from "@/shared/i18n/messages.bn"
import { formatTimeBn } from "@/shared/lib/format"

interface WeekRoutineProps {
  periods: Period[]
  /** Second line of a period, such as the teacher or the class. */
  getDetail: (period: Period) => string
  /** Leave out for people who may only read. */
  onRemove?: (period: Period) => void
}

export function WeekRoutine({
  periods,
  getDetail,
  onRemove,
}: WeekRoutineProps) {
  const days = WEEK_DAYS.map((day) => ({
    day,
    periods: periods.filter((period) => period.day === day),
  })).filter((group) => group.periods.length > 0)

  return (
    <ListCard isEmpty={days.length === 0} emptyMessage={messages.routine.empty}>
      <div className="divide-y">
        {days.map((group) => (
          <div
            key={group.day}
            className="flex flex-col gap-2 p-4 sm:flex-row sm:gap-4"
          >
            <h3 className="w-24 shrink-0 text-sm font-semibold sm:pt-2">
              {messages.days[group.day]}
            </h3>
            <ul className="grid flex-1 gap-2 sm:grid-cols-2 xl:grid-cols-3">
              {group.periods.map((period) => (
                <li
                  key={period.id}
                  className="flex items-start justify-between gap-2 rounded-lg border bg-muted/30 px-3 py-2"
                >
                  <div className="min-w-0 text-sm">
                    <div className="text-xs text-muted-foreground">
                      {formatTimeBn(period.startsAt)} –{" "}
                      {formatTimeBn(period.endsAt)}
                    </div>
                    <div className="font-medium wrap-anywhere">
                      {period.subjectName}
                    </div>
                    <div className="text-xs wrap-anywhere text-muted-foreground">
                      {getDetail(period)}
                    </div>
                  </div>
                  {onRemove ? (
                    <Button
                      type="button"
                      variant="ghost"
                      size="icon-sm"
                      aria-label={`${messages.list.delete}: ${messages.days[period.day]}, ${period.subjectName}, ${formatTimeBn(period.startsAt)}`}
                      onClick={() => onRemove(period)}
                    >
                      <X aria-hidden="true" />
                    </Button>
                  ) : null}
                </li>
              ))}
            </ul>
          </div>
        ))}
      </div>
    </ListCard>
  )
}
