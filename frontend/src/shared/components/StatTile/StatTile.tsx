import type { ReactNode } from "react"

interface StatTileProps {
  label: string
  value: string
  children?: ReactNode
}

/** One number with its label. Place it inside a `dl`. */
export function StatTile({ label, value, children }: StatTileProps) {
  return (
    <div className="flex flex-col gap-1 rounded-xl border bg-card p-4 shadow-xs">
      <dt className="text-xs text-muted-foreground">{label}</dt>
      <dd className="text-3xl leading-tight font-bold">{value}</dd>
      {children ? (
        <dd className="text-xs text-muted-foreground">{children}</dd>
      ) : null}
    </div>
  )
}
