import { useMutation, useQueryClient } from "@tanstack/react-query"

import { applyHold } from "@/features/holds/api/holdsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useApplyHold() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (classId: string) => applyHold(classId),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: queryKeys.classes })
      void queryClient.invalidateQueries({
        queryKey: queryKeys.myHolds,
      })
    },
  })
}
