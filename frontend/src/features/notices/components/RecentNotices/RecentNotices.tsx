import type { ReactNode } from "react"

import { useNotices } from "@/features/notices/hooks/useNotices"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn } from "@/shared/lib/format"

const VISIBLE_NOTICES = 4

interface RecentNoticesProps {
  /** Link to the full list. */
  children?: ReactNode
}

export function RecentNotices({ children }: RecentNoticesProps) {
  return (
    <section
      className="flex min-w-0 flex-col gap-4"
      aria-labelledby="recent-notices-heading"
    >
      <SectionHeading
        id="recent-notices-heading"
        title={messages.dashboard.recentNotices}
      >
        {children}
      </SectionHeading>
      <QueryResult query={useNotices()}>
        {(notices) => (
          <ListCard
            isEmpty={notices.length === 0}
            emptyMessage={messages.notices.empty}
          >
            <ul className="divide-y">
              {notices.slice(0, VISIBLE_NOTICES).map((notice) => (
                <li key={notice.id} className="px-4 py-3">
                  <p className="line-clamp-2 text-sm font-medium">
                    {notice.title}
                  </p>
                  <p className="mt-0.5 text-xs text-muted-foreground">
                    {formatDateBn(notice.postedAt)}
                  </p>
                </li>
              ))}
            </ul>
          </ListCard>
        )}
      </QueryResult>
    </section>
  )
}
