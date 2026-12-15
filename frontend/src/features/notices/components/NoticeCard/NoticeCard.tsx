import { Trash2 } from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import type { Notice } from "@/features/notices/model/types"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn } from "@/shared/lib/format"

interface NoticeCardProps {
  notice: Notice
  isDeleting: boolean
  /** Left out for readers who cannot delete. */
  onDelete?: () => void
}

export function NoticeCard({ notice, isDeleting, onDelete }: NoticeCardProps) {
  return (
    <article className="flex flex-col gap-2 rounded-xl border bg-card p-4 shadow-xs">
      <div className="flex items-start justify-between gap-4">
        <div className="min-w-0">
          <h3 className="text-base font-semibold tracking-tight break-words">
            {notice.title}
          </h3>
          <p className="text-xs text-muted-foreground">
            {formatDateBn(notice.postedAt)}, {notice.postedBy}
          </p>
        </div>
        {onDelete ? (
          <div className="flex shrink-0 items-center gap-2">
            <Badge variant="secondary">
              {messages.notices.audiences[notice.audience]}
            </Badge>
            <Button
              type="button"
              variant="outline"
              size="icon-sm"
              disabled={isDeleting}
              aria-label={`${messages.list.delete}: ${notice.title}`}
              onClick={onDelete}
            >
              <Trash2 aria-hidden="true" />
            </Button>
          </div>
        ) : null}
      </div>
      <p className="text-sm break-words whitespace-pre-line">{notice.body}</p>
    </article>
  )
}
