import { useQuery } from "@tanstack/react-query"

import { getMyFees } from "@/features/fees/api/feesApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useMyFees() {
  return useQuery({
    queryKey: queryKeys.myFees,
    queryFn: getMyFees,
  })
}
