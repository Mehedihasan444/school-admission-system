import { useQuery } from "@tanstack/react-query"

import { getMyProfile } from "@/features/teachers/api/teachersApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useMyTeacherProfile() {
  return useQuery({
    queryKey: queryKeys.myTeacherProfile,
    queryFn: getMyProfile,
  })
}
