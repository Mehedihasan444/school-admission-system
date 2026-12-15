import { useQuery } from "@tanstack/react-query"

import { listNotices } from "@/features/notices/api/noticesApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useNotices() {
  return useQuery({
    queryKey: queryKeys.notices,
    queryFn: listNotices,
  })
}
