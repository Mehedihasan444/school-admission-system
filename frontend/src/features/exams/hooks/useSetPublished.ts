import { useMutation, useQueryClient } from "@tanstack/react-query"

import { setPublished } from "@/features/exams/api/examsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useSetPublished() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({ id, isPublished }: { id: string; isPublished: boolean }) =>
      setPublished(id, isPublished),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.exams }),
  })
}
