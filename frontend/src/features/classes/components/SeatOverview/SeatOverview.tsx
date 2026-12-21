import type { ReactNode } from "react"

import { SeatBar } from "@/features/classes/components/SeatBar"
import { useClasses } from "@/features/classes/hooks/useClasses"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatNumberBn } from "@/shared/lib/format"

interface SeatOverviewProps {
  /** Link to the full list. */
  children?: ReactNode
}

export function SeatOverview({ children }: SeatOverviewProps) {
  return (
    <section
      className="flex min-w-0 flex-col gap-4"
      aria-labelledby="seat-overview-heading"
    >
      <SectionHeading
        id="seat-overview-heading"
        title={messages.dashboard.seatsByClass}
      >
        {children}
      </SectionHeading>
      <QueryResult query={useClasses()}>
        {(classes) => (
          <ListCard
            isEmpty={classes.length === 0}
            emptyMessage={messages.classes.empty}
          >
            <ul className="divide-y">
              {classes.map((item) => (
                <li key={item.id} className="flex flex-col gap-2 px-4 py-3.5">
                  <div className="flex items-baseline justify-between gap-4 text-sm">
                    <span className="min-w-0 truncate font-medium">
                      {item.name}
                    </span>
                    <span className="shrink-0 text-muted-foreground">
                      <strong className="font-semibold text-foreground">
                        {formatNumberBn(item.confirmedSeats)}
                      </strong>
                      {" / "}
                      {formatNumberBn(item.totalSeats)}
                    </span>
                  </div>
                  <SeatBar classSummary={item} />
                  {item.heldSeats > 0 ? (
                    <p className="text-xs text-muted-foreground">
                      {messages.classes.heldSeats}{" "}
                      {formatNumberBn(item.heldSeats)}
                    </p>
                  ) : null}
                </li>
              ))}
            </ul>
          </ListCard>
        )}
      </QueryResult>
    </section>
  )
}
