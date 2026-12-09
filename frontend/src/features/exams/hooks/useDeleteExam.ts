import { useMutation, useQueryClient } from "@tanstack/react-query"

import { deleteExam } from "@/features/exams/api/examsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useDeleteExam() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: deleteExam,
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.exams }),
  })
}
