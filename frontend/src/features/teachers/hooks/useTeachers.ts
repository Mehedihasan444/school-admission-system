import { keepPreviousData, useQuery } from "@tanstack/react-query"

import { listTeachers } from "@/features/teachers/api/teachersApi"
import type { TeacherFilter } from "@/features/teachers/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

export function useTeachers(filter: TeacherFilter) {
  return useQuery({
    queryKey: [...queryKeys.teachers, filter],
    queryFn: () => listTeachers(filter),
    placeholderData: keepPreviousData,
  })
}
