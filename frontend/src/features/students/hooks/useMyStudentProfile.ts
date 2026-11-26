import { useQuery } from "@tanstack/react-query"

import { getMyProfile } from "@/features/students/api/studentsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useMyStudentProfile() {
  return useQuery({
    queryKey: queryKeys.myStudentProfile,
    queryFn: getMyProfile,
  })
}
