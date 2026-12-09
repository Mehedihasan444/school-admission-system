import { useMutation, useQueryClient } from "@tanstack/react-query"

import { createExam } from "@/features/exams/api/examsApi"
import type { ExamInput } from "@/features/exams/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

export function useCreateExam(classId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (input: ExamInput) => createExam(classId, input),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.exams }),
  })
}
