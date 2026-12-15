import { useDashboard } from "@/features/dashboard/hooks/useDashboard"
import type { Dashboard } from "@/features/dashboard/model/types"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { StatTile } from "@/shared/components/StatTile"
import { messages } from "@/shared/i18n/messages.bn"
import { formatAmount, formatNumberBn } from "@/shared/lib/format"

const { dashboard: text, attendance } = messages

function getAttendance({ attendanceToday }: Dashboard) {
  const { present, late, absent } = attendanceToday
  const marked = present + late + absent
  const attended = present + late

  return {
    value:
      marked === 0
        ? "—"
        : `${formatNumberBn(Math.round((attended / marked) * 100))}%`,
    note:
      marked === 0
        ? text.notMarked
        : [
            `${attendance.status.PRESENT} ${formatNumberBn(present)}`,
            `${attendance.status.LATE} ${formatNumberBn(late)}`,
            `${attendance.status.ABSENT} ${formatNumberBn(absent)}`,
          ].join(", "),
  }
}

export function DashboardPanel() {
  return (
    <section
      className="flex flex-col gap-4"
      aria-labelledby="dashboard-heading"
    >
      <SectionHeading id="dashboard-heading" title={text.heading} />
      <QueryResult query={useDashboard()}>
        {(data) => {
          const today = getAttendance(data)

          return (
            <dl className="grid grid-cols-2 gap-3 lg:grid-cols-4">
              <StatTile
                label={text.students}
                value={formatNumberBn(data.studentCount)}
              />
              <StatTile
                label={text.teachers}
                value={formatNumberBn(data.teacherCount)}
              />
              <StatTile
                label={text.classes}
                value={formatNumberBn(data.classCount)}
              />
              <StatTile
                label={text.seats}
                value={formatNumberBn(data.confirmedSeats)}
              >
                {text.totalSeats} {formatNumberBn(data.totalSeats)}
              </StatTile>
              <StatTile label={text.attendanceToday} value={today.value}>
                {today.note}
              </StatTile>
              <StatTile
                label={text.collected}
                value={formatAmount(data.fees.collected)}
              />
              <StatTile
                label={text.outstanding}
                value={formatAmount(data.fees.outstanding)}
              />
            </dl>
          )
        }}
      </QueryResult>
    </section>
  )
}
