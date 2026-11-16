import { useMutation } from "@tanstack/react-query"

import { register, type RegisterInput } from "@/features/auth/api/authApi"
import { setSession } from "@/shared/api/session"

export function useRegister() {
  return useMutation({
    mutationFn: (input: RegisterInput) => register(input),
    onSuccess: setSession,
  })
}
