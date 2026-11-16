import { useMutation, useQueryClient } from "@tanstack/react-query"

import { cancelHold } from "@/features/holds/api/holdsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useCancelHold() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (holdId: string) => cancelHold(holdId),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: queryKeys.classes })
      void queryClient.invalidateQueries({
        queryKey: queryKeys.myHolds,
      })
    },
  })
}
