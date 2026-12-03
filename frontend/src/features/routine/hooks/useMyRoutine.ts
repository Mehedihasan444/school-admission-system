import { useQuery } from "@tanstack/react-query"

import { getMyRoutine } from "@/features/routine/api/routineApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useMyRoutine() {
  return useQuery({ queryKey: queryKeys.myRoutine, queryFn: getMyRoutine })
}
