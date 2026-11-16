import { useMutation } from "@tanstack/react-query"

import { logout } from "@/features/auth/api/authApi"
import { setSession } from "@/shared/api/session"

export function useLogout() {
  return useMutation({
    mutationFn: logout,
    onSuccess: () => setSession(null),
  })
}
