import { useMutation, useQueryClient } from "@tanstack/react-query"

import { removePeriod } from "@/features/routine/api/routineApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useRemovePeriod() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: removePeriod,
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.routine }),
  })
}
