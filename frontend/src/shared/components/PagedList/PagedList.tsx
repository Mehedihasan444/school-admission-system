import type { ReactNode } from "react"
import type { UseQueryResult } from "@tanstack/react-query"

import type { Paged } from "@/shared/api/paging"
import { ListCard } from "@/shared/components/ListCard"
import { Pagination } from "@/shared/components/Pagination"
import { QueryResult } from "@/shared/components/QueryResult"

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
  return (
    <QueryResult query={query}>
      {({ items, total, page, pageSize }) => (
        <>
          <ListCard isEmpty={items.length === 0} emptyMessage={emptyMessage}>
            {children(items)}
          </ListCard>
          <Pagination
            page={page}
            pageSize={pageSize}
            total={total}
            onPageChange={onPageChange}
          />
        </>
      )}
    </QueryResult>
  )
}
