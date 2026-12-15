import { useState } from "react"

import { Button } from "@/components/ui/button"
import { NoticeCard } from "@/features/notices/components/NoticeCard"
import { NoticeDialog } from "@/features/notices/components/NoticeDialog"
import { useDeleteNotice } from "@/features/notices/hooks/useDeleteNotice"
import { useNotices } from "@/features/notices/hooks/useNotices"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"

interface NoticeBoardProps {
  canEdit?: boolean
}

export function NoticeBoard({ canEdit = false }: NoticeBoardProps) {
  const [isAdding, setIsAdding] = useState(false)
  const noticesQuery = useNotices()
  const deletion = useDeleteNotice()

  return (
    <section className="flex flex-col gap-4" aria-labelledby="notices-heading">
      <SectionHeading id="notices-heading" title={messages.notices.heading}>
        {canEdit ? (
          <Button type="button" size="sm" onClick={() => setIsAdding(true)}>
            {messages.notices.add}
          </Button>
        ) : null}
      </SectionHeading>

      {deletion.error ? <InlineError error={deletion.error} /> : null}

      <QueryResult query={noticesQuery}>
        {(notices) =>
          notices.length === 0 ? (
            <ListCard isEmpty emptyMessage={messages.notices.empty}>
              {null}
            </ListCard>
          ) : (
            <div className="flex flex-col gap-3">
              {notices.map((notice) => (
                <NoticeCard
                  key={notice.id}
                  notice={notice}
                  isDeleting={deletion.isPending}
                  onDelete={
                    canEdit ? () => deletion.mutate(notice.id) : undefined
                  }
                />
              ))}
            </div>
          )
        }
      </QueryResult>

      {isAdding ? <NoticeDialog onClose={() => setIsAdding(false)} /> : null}
    </section>
  )
}
