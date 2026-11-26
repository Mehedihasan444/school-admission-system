import { useMutation, useQueryClient } from "@tanstack/react-query"

import { createTeacher } from "@/features/auth/api/authApi"
import type { AccountInput } from "@/features/auth/model/accountValidation"
import { queryKeys } from "@/shared/api/queryKeys"

export function useCreateTeacher() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (input: AccountInput) => createTeacher(input),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.teachers }),
  })
}
