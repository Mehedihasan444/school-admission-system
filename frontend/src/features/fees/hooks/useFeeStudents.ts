import { useQuery } from "@tanstack/react-query"

import { listFeeStudents } from "@/features/fees/api/feesApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useFeeStudents(feeId: string) {
  return useQuery({
    queryKey: [...queryKeys.fees, feeId, "students"],
    queryFn: () => listFeeStudents(feeId),
  })
}
