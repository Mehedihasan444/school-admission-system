import { Button } from "@/components/ui/button"
import { messages } from "@/shared/i18n/messages.bn"
import { formatNumberBn } from "@/shared/lib/format"

interface PaginationProps {
  page: number
  pageSize: number
  total: number
  onPageChange: (page: number) => void
}

export function Pagination({
  page,
  pageSize,
  total,
  onPageChange,
}: PaginationProps) {
  const pageCount = Math.max(1, Math.ceil(total / pageSize))

  return (
    <nav
      className="flex items-center justify-between gap-3 text-xs text-muted-foreground"
      aria-label={messages.list.pagination}
    >
      <span>
        {messages.list.total} {formatNumberBn(total)}
      </span>
      {pageCount > 1 ? (
        <div className="flex items-center gap-2">
          <Button
            type="button"
            variant="outline"
            size="sm"
            disabled={page <= 1}
            onClick={() => onPageChange(page - 1)}
          >
            {messages.list.previous}
          </Button>
          <span>
            {formatNumberBn(page)} / {formatNumberBn(pageCount)}
          </span>
          <Button
            type="button"
            variant="outline"
            size="sm"
            disabled={page >= pageCount}
            onClick={() => onPageChange(page + 1)}
          >
            {messages.list.next}
          </Button>
        </div>
      ) : null}
    </nav>
  )
}
