import { useMutation, useQueryClient } from "@tanstack/react-query"

import { postNotice } from "@/features/notices/api/noticesApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function usePostNotice() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: postNotice,
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.notices }),
  })
}
