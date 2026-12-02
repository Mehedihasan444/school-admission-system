import type { ReactNode } from "react"
import type { UseQueryResult } from "@tanstack/react-query"

import { Button } from "@/components/ui/button"
import { Skeleton } from "@/components/ui/skeleton"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

interface QueryResultProps<T> {
  query: UseQueryResult<T>
  children: (data: T) => ReactNode
}

/** Loading and error states around the data of a query. */
export function QueryResult<T>({ query, children }: QueryResultProps<T>) {
  if (query.isPending) {
    return (
      <div className="flex flex-col gap-2" aria-busy="true">
        {[0, 1, 2].map((index) => (
          <Skeleton key={index} className="h-10 w-full" />
        ))}
        <span className="sr-only">{messages.list.loading}</span>
      </div>
    )
  }

  if (query.isError) {
    return (
      <div className="flex flex-col items-start gap-3 rounded-xl border border-destructive/20 bg-destructive/5 p-4">
        <InlineError error={query.error} />
        <Button
          variant="outline"
          size="sm"
          onClick={() => void query.refetch()}
        >
          {messages.retry}
        </Button>
      </div>
    )
  }

  return children(query.data)
}
