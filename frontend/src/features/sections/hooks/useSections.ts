import { useQuery } from "@tanstack/react-query"

import { listSections } from "@/features/sections/api/sectionsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useSections(classId: string) {
  return useQuery({
    queryKey: [...queryKeys.sections, classId],
    queryFn: () => listSections(classId),
  })
}
