import { useMutation, useQueryClient } from "@tanstack/react-query"

import { deleteFee } from "@/features/fees/api/feesApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useDeleteFee() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: deleteFee,
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.fees }),
  })
}
