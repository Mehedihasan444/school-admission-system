import { useQuery } from "@tanstack/react-query"

import { getMarks } from "@/features/exams/api/examsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useMarks(examId: string, subjectId: string) {
  return useQuery({
    queryKey: [...queryKeys.marks, examId, subjectId],
    queryFn: () => getMarks(examId, subjectId),
  })
}
