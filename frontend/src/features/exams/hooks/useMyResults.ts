import { useQuery } from "@tanstack/react-query"

import { getMyResults } from "@/features/exams/api/examsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useMyResults() {
  return useQuery({
    queryKey: queryKeys.myResults,
    queryFn: getMyResults,
  })
}
