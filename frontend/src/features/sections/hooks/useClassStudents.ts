import { useQuery } from "@tanstack/react-query"

import { listClassStudents } from "@/features/sections/api/sectionsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useClassStudents(classId: string) {
  return useQuery({
    queryKey: [...queryKeys.sections, classId, "students"],
    queryFn: () => listClassStudents(classId),
  })
}
