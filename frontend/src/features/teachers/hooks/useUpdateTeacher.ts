import { useMutation, useQueryClient } from "@tanstack/react-query"

import { updateTeacher } from "@/features/teachers/api/teachersApi"
import type { TeacherInput } from "@/features/teachers/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

export function useUpdateTeacher(id: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (input: TeacherInput) => updateTeacher(id, input),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.teachers }),
  })
}
