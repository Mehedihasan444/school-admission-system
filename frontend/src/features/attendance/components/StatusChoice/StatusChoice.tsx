import {
  ATTENDANCE_STATUSES,
  type AttendanceStatus,
} from "@/features/attendance/model/types"
import { messages } from "@/shared/i18n/messages.bn"

interface StatusChoiceProps {
  studentId: string
  studentName: string
  value: AttendanceStatus | null
  onChange: (status: AttendanceStatus) => void
}

export function StatusChoice({
  studentId,
  studentName,
  value,
  onChange,
}: StatusChoiceProps) {
  return (
    <fieldset className="flex w-fit gap-1 rounded-lg border p-0.5">
      <legend className="sr-only">{studentName}</legend>
      {ATTENDANCE_STATUSES.map((status) => (
        <label
          key={status}
          className="cursor-pointer rounded-md px-2.5 py-1 text-xs font-medium text-muted-foreground has-checked:bg-primary has-checked:text-primary-foreground has-focus-visible:ring-2 has-focus-visible:ring-ring"
        >
          <input
            type="radio"
            className="sr-only"
            name={`attendance-${studentId}`}
            checked={value === status}
            onChange={() => onChange(status)}
          />
          {messages.attendance.status[status]}
        </label>
      ))}
    </fieldset>
  )
}
