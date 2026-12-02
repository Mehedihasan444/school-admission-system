import { useMutation, useQueryClient } from "@tanstack/react-query"

import { changeSection } from "@/features/sections/api/sectionsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useChangeSection() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: changeSection,
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.sections }),
  })
}
