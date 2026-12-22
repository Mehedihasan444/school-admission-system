import { useMutation, useQuery } from "@tanstack/react-query"

import { listDemoRoles, loginAsDemo } from "@/features/auth/api/authApi"
import { setSession } from "@/shared/api/session"

export function useDemoRoles() {
  return useQuery({
    queryKey: ["auth", "demo-roles"],
    queryFn: listDemoRoles,
    staleTime: Infinity,
  })
}

export function useDemoLogin() {
  return useMutation({
    mutationFn: loginAsDemo,
    onSuccess: setSession,
  })
}
