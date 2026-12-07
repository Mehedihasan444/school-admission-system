import { useState } from "react"
import { CheckCircle2 } from "lucide-react"

import { Button } from "@/components/ui/button"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { StatusChoice } from "@/features/attendance/components/StatusChoice"
import { useMarkAttendance } from "@/features/attendance/hooks/useMarkAttendance"
import type {
  AttendanceEntry,
  AttendanceRow,
  AttendanceStatus,
} from "@/features/attendance/model/types"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { messages } from "@/shared/i18n/messages.bn"

interface DaySheetProps {
  sectionId: string
  date: string
  rows: AttendanceRow[]
}

type Changes = Record<string, AttendanceStatus>

export function DaySheet({ sectionId, date, rows }: DaySheetProps) {
  const [changes, setChanges] = useState<Changes>({})
  const mutation = useMarkAttendance(sectionId, date)

  const getStatus = (row: AttendanceRow) => changes[row.studentId] ?? row.status
  const unmarked = rows.filter((row) => getStatus(row) === null)
  const entries: AttendanceEntry[] = Object.entries(changes).map(
    ([studentId, status]) => ({ studentId, status })
  )

  const change = (next: Changes) => {
    setChanges((current) => ({ ...current, ...next }))
    mutation.reset()
  }

  const markRestPresent = () =>
    change(
      Object.fromEntries(unmarked.map((row) => [row.studentId, "PRESENT"]))
    )

  return (
    <>
      <ListCard
        isEmpty={rows.length === 0}
        emptyMessage={messages.attendance.noStudents}
      >
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead>{messages.profile.fullName}</TableHead>
              <TableHead>{messages.attendance.heading}</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {rows.map((row) => (
              <TableRow key={row.studentId}>
                <TableCell className="font-medium whitespace-normal">
                  {row.fullName}
                </TableCell>
                <TableCell>
                  <StatusChoice
                    studentId={row.studentId}
                    studentName={row.fullName}
                    value={getStatus(row)}
                    onChange={(status) => change({ [row.studentId]: status })}
                  />
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </ListCard>

      {mutation.error ? <InlineError error={mutation.error} /> : null}
      {mutation.isSuccess ? (
        <div
          className="flex items-center gap-1.5 text-xs font-medium text-emerald-600"
          role="status"
        >
          <CheckCircle2 className="size-3.5" />
          <span>{messages.attendance.saved}</span>
        </div>
      ) : null}

      {rows.length > 0 ? (
        <div className="flex flex-wrap justify-end gap-2">
          <Button
            type="button"
            variant="outline"
            disabled={unmarked.length === 0}
            onClick={markRestPresent}
          >
            {messages.attendance.markRestPresent}
          </Button>
          <Button
            type="button"
            disabled={entries.length === 0 || mutation.isPending}
            onClick={() =>
              mutation.mutate(entries, { onSuccess: () => setChanges({}) })
            }
          >
            {mutation.isPending
              ? messages.profile.saving
              : messages.profile.save}
          </Button>
        </div>
      ) : null}
    </>
  )
}
