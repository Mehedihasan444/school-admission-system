import { useMutation, useQueryClient } from "@tanstack/react-query"

import { confirmHold } from "@/features/holds/api/holdsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useConfirmHold() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (holdId: string) => confirmHold(holdId),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: queryKeys.classes })
      void queryClient.invalidateQueries({
        queryKey: queryKeys.myHolds,
      })
      void queryClient.invalidateQueries({
        queryKey: queryKeys.myStudentProfile,
      })
    },
  })
}
