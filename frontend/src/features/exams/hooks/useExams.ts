import { useQuery } from "@tanstack/react-query"

import { listExams } from "@/features/exams/api/examsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useExams(classId: string) {
  return useQuery({
    queryKey: [...queryKeys.exams, classId],
    queryFn: () => listExams(classId),
  })
}
