import type { Dashboard } from "@/features/dashboard/model/types"
import { api } from "@/shared/api/httpClient"

export function getDashboard(): Promise<Dashboard> {
  return api<Dashboard>("/dashboard")
}
