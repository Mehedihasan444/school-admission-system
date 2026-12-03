import { useMutation, useQueryClient } from "@tanstack/react-query"

import {
  createSubject,
  updateSubject,
} from "@/features/subjects/api/subjectsApi"
import type { SubjectInput } from "@/features/subjects/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

/** Updates the subject, or creates one when there is no id. */
export function useSaveSubject(classId: string, id?: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (input: SubjectInput) =>
      id ? updateSubject(id, input) : createSubject(classId, input),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.subjects }),
  })
}
