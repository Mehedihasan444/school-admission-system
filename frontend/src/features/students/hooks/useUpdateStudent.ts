import { useMutation, useQueryClient } from "@tanstack/react-query"

import { updateStudent } from "@/features/students/api/studentsApi"
import type { StudentInput } from "@/features/students/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

export function useUpdateStudent(id: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (input: StudentInput) => updateStudent(id, input),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.students }),
  })
}
