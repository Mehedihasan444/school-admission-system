import { keepPreviousData, useQuery } from "@tanstack/react-query"

import { listStudents } from "@/features/students/api/studentsApi"
import type { StudentFilter } from "@/features/students/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

export function useStudents(filter: StudentFilter) {
  return useQuery({
    queryKey: [...queryKeys.students, filter],
    queryFn: () => listStudents(filter),
    placeholderData: keepPreviousData,
  })
}
