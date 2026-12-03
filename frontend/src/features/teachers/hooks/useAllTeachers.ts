import { useQuery } from "@tanstack/react-query"

import { listAllTeachers } from "@/features/teachers/api/teachersApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useAllTeachers() {
  return useQuery({
    queryKey: [...queryKeys.teachers, "all"],
    queryFn: listAllTeachers,
  })
}
