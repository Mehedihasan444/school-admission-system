import { useMutation, useQueryClient } from "@tanstack/react-query"

import { deleteSubject } from "@/features/subjects/api/subjectsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useDeleteSubject() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: deleteSubject,
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.subjects }),
  })
}
