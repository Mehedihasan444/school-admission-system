import { useMutation, useQueryClient } from "@tanstack/react-query"

import { deleteNotice } from "@/features/notices/api/noticesApi"
import { queryKeys } from "@/shared/api/queryKeys"

export function useDeleteNotice() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: deleteNotice,
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.notices }),
  })
}
