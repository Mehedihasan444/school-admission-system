import { X } from "lucide-react"

import { Button } from "@/components/ui/button"
import {
  WEEK_DAYS,
  type Period,
  type WeekDay,
} from "@/features/routine/model/types"
import { cn } from "@/lib/utils"
import { ListCard } from "@/shared/components/ListCard"
import { messages } from "@/shared/i18n/messages.bn"
import { formatTimeRangeBn } from "@/shared/lib/format"
import { getSchoolToday } from "@/shared/lib/schoolCalendar"

const WEEKEND: WeekDay[] = ["FRIDAY", "SATURDAY"]

interface WeekRoutineProps {
  periods: Period[]
  /** Second line of a period, such as the teacher or the class. */
  getDetail: (period: Period) => string
  /** Leave out for people who may only read. */
  onRemove?: (period: Period) => void
}

/** One column per day on wide screens, one block per day on phones. */
export function WeekRoutine({
  periods,
  getDetail,
  onRemove,
}: WeekRoutineProps) {
  const today = WEEK_DAYS[new Date(getSchoolToday()).getUTCDay()]
  const days = WEEK_DAYS.map((day) => ({
    day,
    periods: periods.filter((period) => period.day === day),
  })).filter(
    (group) => group.periods.length > 0 || !WEEKEND.includes(group.day)
  )

  return (
    <ListCard
      isEmpty={periods.length === 0}
      emptyMessage={messages.routine.empty}
    >
      <div className="grid divide-y lg:auto-cols-fr lg:grid-flow-col lg:divide-x lg:divide-y-0">
        {days.map((group) => (
          <div
            key={group.day}
            className={cn(
              "min-w-0",
              group.periods.length === 0 && "hidden lg:block"
            )}
          >
            <h3
              className={cn(
                "border-b bg-muted/60 px-3 py-2.5 text-sm font-semibold",
                group.day === today && "bg-primary text-primary-foreground"
              )}
            >
              {messages.days[group.day]}
            </h3>
            <ul className="divide-y">
              {group.periods.map((period) => (
                <li key={period.id} className="flex items-start gap-1 p-3">
                  <div className="min-w-0 flex-1 text-sm">
                    <div className="text-xs text-muted-foreground">
                      {formatTimeRangeBn(period.startsAt, period.endsAt)}
                    </div>
                    <div className="mt-0.5 font-semibold wrap-anywhere">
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
                      className="-mt-1 -mr-1.5 text-muted-foreground"
                      aria-label={`${messages.list.delete}: ${messages.days[period.day]}, ${period.subjectName}, ${formatTimeRangeBn(period.startsAt, period.endsAt)}`}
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
