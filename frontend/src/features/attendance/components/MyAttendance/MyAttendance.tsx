import { useMyAttendance } from "@/features/attendance/hooks/useMyAttendance"
import type { MyAttendanceDay } from "@/features/attendance/model/types"
import { DataTable, type DataColumn } from "@/shared/components/DataTable"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { StatTile } from "@/shared/components/StatTile"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn, formatNumberBn } from "@/shared/lib/format"

const { status: statusLabels } = messages.attendance

const columns: DataColumn<MyAttendanceDay>[] = [
  {
    header: messages.attendance.date,
    cell: ({ date }) => (
      <span className="font-medium">{formatDateBn(date)}</span>
    ),
  },
  {
    header: messages.classes.name,
    cell: ({ className, sectionName }) => `${className} (${sectionName})`,
  },
  {
    header: messages.attendance.heading,
    cell: ({ status }) => statusLabels[status],
  },
]

export function MyAttendance() {
  return (
    <section
      className="flex flex-col gap-4"
      aria-labelledby="my-attendance-heading"
    >
      <h2
        id="my-attendance-heading"
        className="text-lg font-semibold tracking-tight"
      >
        {messages.attendance.myHeading}
      </h2>
      <QueryResult query={useMyAttendance()}>
        {({ present, late, absent, recent }) => (
          <>
            <dl className="grid grid-cols-3 gap-3">
              {[
                { label: statusLabels.PRESENT, count: present },
                { label: statusLabels.LATE, count: late },
                { label: statusLabels.ABSENT, count: absent },
              ].map(({ label, count }) => (
                <StatTile
                  key={label}
                  label={label}
                  value={formatNumberBn(count)}
                />
              ))}
            </dl>
            <ListCard
              isEmpty={recent.length === 0}
              emptyMessage={messages.attendance.empty}
            >
              <DataTable
                columns={columns}
                rows={recent}
                getKey={({ date, className, sectionName }) =>
                  `${date}-${className}-${sectionName}`
                }
              />
            </ListCard>
          </>
        )}
      </QueryResult>
    </section>
  )
}
