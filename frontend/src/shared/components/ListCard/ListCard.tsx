import type { ReactNode } from "react"

interface ListCardProps {
  isEmpty: boolean
  emptyMessage: string
  children: ReactNode
}

export function ListCard({ isEmpty, emptyMessage, children }: ListCardProps) {
  if (isEmpty) {
    return (
      <div className="rounded-xl border border-dashed bg-muted/30 px-6 py-12 text-center">
        <p className="text-sm font-medium text-muted-foreground">
          {emptyMessage}
        </p>
      </div>
    )
  }

  return (
    <div className="overflow-hidden rounded-xl border bg-card shadow-xs">
      {children}
    </div>
  )
}
