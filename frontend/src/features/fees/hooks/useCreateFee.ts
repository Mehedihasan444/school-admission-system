import { useMutation, useQueryClient } from "@tanstack/react-query"

import { createFee } from "@/features/fees/api/feesApi"
import type { FeeInput } from "@/features/fees/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

export function useCreateFee(classId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (input: FeeInput) => createFee(classId, input),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.fees }),
  })
}
