import { useQuery } from "@tanstack/react-query"

import { listMyHolds } from "@/features/holds/api/holdsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export const MY_HOLDS_POLL_INTERVAL_MS = 3000

export function useMyHolds() {
  return useQuery({
    queryKey: queryKeys.myHolds,
    queryFn: listMyHolds,
    refetchInterval: MY_HOLDS_POLL_INTERVAL_MS,
    refetchIntervalInBackground: false,
  })
}
