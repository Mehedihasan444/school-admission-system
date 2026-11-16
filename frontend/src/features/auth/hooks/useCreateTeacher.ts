import { useMutation } from "@tanstack/react-query"

import { createTeacher } from "@/features/auth/api/authApi"
import type { AccountInput } from "@/features/auth/model/accountValidation"

export function useCreateTeacher() {
  return useMutation({
    mutationFn: (input: AccountInput) => createTeacher(input),
  })
}
