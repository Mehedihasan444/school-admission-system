import { useMutation, useQueryClient } from "@tanstack/react-query"

import { deleteSection } from "@/features/sections/api/sectionsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useDeleteSection() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: deleteSection,
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.sections }),
  })
}
