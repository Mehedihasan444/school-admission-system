import { useQuery } from "@tanstack/react-query"

import { getAttendance } from "@/features/attendance/api/attendanceApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useAttendance(sectionId: string, date: string) {
  return useQuery({
    queryKey: [...queryKeys.attendance, sectionId, date],
    queryFn: () => getAttendance(sectionId, date),
  })
}
