import { useMutation, useQueryClient } from "@tanstack/react-query"

import { enterMarks } from "@/features/exams/api/examsApi"
import type { MarkEntry } from "@/features/exams/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

export function useEnterMarks(examId: string, subjectId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (entries: MarkEntry[]) =>
      enterMarks(examId, subjectId, entries),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.marks }),
  })
}
