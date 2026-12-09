import { useQuery } from "@tanstack/react-query"

import { listMySubjects } from "@/features/subjects/api/subjectsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useMySubjects() {
  return useQuery({
    queryKey: queryKeys.mySubjects,
    queryFn: listMySubjects,
  })
}
