import { useMutation, useQueryClient } from "@tanstack/react-query"

import { addPeriod } from "@/features/routine/api/routineApi"
import type { PeriodInput } from "@/features/routine/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

export function useAddPeriod(sectionId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (input: PeriodInput) => addPeriod(sectionId, input),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.routine }),
  })
}
