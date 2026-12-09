import { useQuery } from "@tanstack/react-query"

import { getExamResults } from "@/features/exams/api/examsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useExamResults(examId: string) {
  return useQuery({
    queryKey: [...queryKeys.examResults, examId],
    queryFn: () => getExamResults(examId),
  })
}
