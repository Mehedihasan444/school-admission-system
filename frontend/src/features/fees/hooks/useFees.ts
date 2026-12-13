import { useQuery } from "@tanstack/react-query"

import { listFees } from "@/features/fees/api/feesApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useFees(classId: string) {
  return useQuery({
    queryKey: [...queryKeys.fees, classId],
    queryFn: () => listFees(classId),
  })
}
