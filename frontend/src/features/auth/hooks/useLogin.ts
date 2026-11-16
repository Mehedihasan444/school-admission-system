import { useMutation } from "@tanstack/react-query"

import { login, type LoginInput } from "@/features/auth/api/authApi"
import { setSession } from "@/shared/api/session"

export function useLogin() {
  return useMutation({
    mutationFn: (input: LoginInput) => login(input),
    onSuccess: setSession,
  })
}
