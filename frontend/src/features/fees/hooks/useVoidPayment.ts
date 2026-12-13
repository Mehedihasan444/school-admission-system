import { useMutation, useQueryClient } from "@tanstack/react-query"

import { voidPayment } from "@/features/fees/api/feesApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useVoidPayment() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: voidPayment,
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.fees }),
  })
}
