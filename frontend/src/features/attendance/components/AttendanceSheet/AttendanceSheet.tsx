import { useState } from "react"

import { DaySheet } from "@/features/attendance/components/DaySheet"
import { useAttendance } from "@/features/attendance/hooks/useAttendance"
import { FilterField } from "@/shared/components/FilterField"
import { FormField } from "@/shared/components/FormField"
import { QueryResult } from "@/shared/components/QueryResult"
import { messages } from "@/shared/i18n/messages.bn"
import { getSchoolToday } from "@/shared/lib/schoolCalendar"

interface AttendanceSheetProps {
  sectionId: string
}

export function AttendanceSheet({ sectionId }: AttendanceSheetProps) {
  const today = getSchoolToday()
  const [date, setDate] = useState(today)
  const attendanceQuery = useAttendance(sectionId, date)

  return (
    <>
      <FilterField>
        <FormField
          id="attendance-date"
          type="date"
          label={messages.attendance.date}
          value={date}
          max={today}
          onValueChange={(value) => setDate(value || today)}
        />
      </FilterField>
      <QueryResult query={attendanceQuery}>
        {(rows) => (
          <DaySheet key={date} sectionId={sectionId} date={date} rows={rows} />
        )}
      </QueryResult>
    </>
  )
}
