import { useQuery } from "@tanstack/react-query"

import { listClasses } from "@/features/classes/api/classesApi"
import type { ClassSummary } from "@/features/classes/model/types"
import { queryKeys } from "@/shared/api/queryKeys"

export const CLASSES_POLL_INTERVAL_MS = 3000

/** Numeric order, so that class 10 comes after class 9. */
function sortByName(classes: ClassSummary[]): ClassSummary[] {
  return classes.toSorted((a, b) =>
    a.name.localeCompare(b.name, "bn", { numeric: true })
  )
}

export function useClasses() {
  return useQuery({
    queryKey: queryKeys.classes,
    queryFn: listClasses,
    select: sortByName,
    refetchInterval: CLASSES_POLL_INTERVAL_MS,
    refetchIntervalInBackground: false,
  })
}
