import { useQuery } from "@tanstack/react-query"

import { listMySections } from "@/features/sections/api/sectionsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useMySections() {
  return useQuery({
    queryKey: queryKeys.mySections,
    queryFn: listMySections,
  })
}
