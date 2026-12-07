import { useQuery } from "@tanstack/react-query"

import { getMyAttendance } from "@/features/attendance/api/attendanceApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useMyAttendance() {
  return useQuery({
    queryKey: queryKeys.myAttendance,
    queryFn: getMyAttendance,
  })
}
