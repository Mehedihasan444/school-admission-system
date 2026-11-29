import type { ReactNode } from "react"
import type { UseQueryResult } from "@tanstack/react-query"

import { Button } from "@/components/ui/button"
import { Skeleton } from "@/components/ui/skeleton"
import type { Paged } from "@/shared/api/paging"
import { InlineError } from "@/shared/components/InlineError"
import { Pagination } from "@/shared/components/Pagination"
import { messages } from "@/shared/i18n/messages.bn"

interface PagedListProps<T> {
  query: UseQueryResult<Paged<T>>
  emptyMessage: string
  onPageChange: (page: number) => void
  children: (items: T[]) => ReactNode
}

/** Loading, error and empty states around one page of results. */
export function PagedList<T>({
  query,
  emptyMessage,
  onPageChange,
  children,
}: PagedListProps<T>) {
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

  const { items, total, page, pageSize } = query.data
  return (
    <>
      {items.length === 0 ? (
        <div className="rounded-xl border border-dashed bg-muted/30 px-6 py-12 text-center">
          <p className="text-sm font-medium text-muted-foreground">
            {emptyMessage}
          </p>
        </div>
      ) : (
        <div className="overflow-hidden rounded-xl border bg-card shadow-xs">
          {children(items)}
        </div>
      )}
      <Pagination
        page={page}
        pageSize={pageSize}
        total={total}
        onPageChange={onPageChange}
      />
    </>
  )
}
