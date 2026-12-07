import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { useMyAttendance } from "@/features/attendance/hooks/useMyAttendance"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn, formatNumberBn } from "@/shared/lib/format"

const { status: statusLabels } = messages.attendance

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
                <div
                  key={label}
                  className="rounded-xl border bg-card p-4 shadow-xs"
                >
                  <dt className="text-xs text-muted-foreground">{label}</dt>
                  <dd className="text-2xl font-bold">
                    {formatNumberBn(count)}
                  </dd>
                </div>
              ))}
            </dl>
            <ListCard
              isEmpty={recent.length === 0}
              emptyMessage={messages.attendance.empty}
            >
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>{messages.attendance.date}</TableHead>
                    <TableHead>{messages.classes.name}</TableHead>
                    <TableHead>{messages.attendance.heading}</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {recent.map((day) => (
                    <TableRow
                      key={`${day.date}-${day.className}-${day.sectionName}`}
                    >
                      <TableCell>{formatDateBn(day.date)}</TableCell>
                      <TableCell>
                        {day.className} ({day.sectionName})
                      </TableCell>
                      <TableCell>{statusLabels[day.status]}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </ListCard>
          </>
        )}
      </QueryResult>
    </section>
  )
}
