import { useQuery } from "@tanstack/react-query"

import { getDashboard } from "@/features/dashboard/api/dashboardApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useDashboard() {
  return useQuery({
    queryKey: queryKeys.dashboard,
    queryFn: getDashboard,
  })
}
