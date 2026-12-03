import { useQuery } from "@tanstack/react-query"

import { listSubjects } from "@/features/subjects/api/subjectsApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useSubjects(classId: string) {
  return useQuery({
    queryKey: [...queryKeys.subjects, classId],
    queryFn: () => listSubjects(classId),
  })
}
