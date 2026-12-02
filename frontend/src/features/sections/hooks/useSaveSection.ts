import { useMutation, useQueryClient } from "@tanstack/react-query"

import {
  createSection,
  renameSection,
} from "@/features/sections/api/sectionsApi"
import { queryKeys } from "@/shared/api/queryKeys"

/** Renames the section, or creates one when there is no id. */
export function useSaveSection(classId: string, id?: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (name: string) =>
      id ? renameSection(id, name) : createSection(classId, name),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.sections }),
  })
}
