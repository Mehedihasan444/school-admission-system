import { useMutation, useQueryClient } from "@tanstack/react-query"

import { recordPayment } from "@/features/fees/api/feesApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useRecordPayment(feeId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (studentId: string) => recordPayment(feeId, studentId),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.fees }),
  })
}
