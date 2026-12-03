import { useQuery } from "@tanstack/react-query"

import { getSectionRoutine } from "@/features/routine/api/routineApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useSectionRoutine(sectionId: string) {
  return useQuery({
    queryKey: [...queryKeys.routine, sectionId],
    queryFn: () => getSectionRoutine(sectionId),
  })
}
