import { useMutation, useQueryClient } from "@tanstack/react-query"

import { markAttendance } from "@/features/attendance/api/attendanceApi"
import type { AttendanceEntry } from "@/features/attendance/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

export function useMarkAttendance(sectionId: string, date: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (entries: AttendanceEntry[]) =>
      markAttendance(sectionId, date, entries),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.attendance }),
  })
}
