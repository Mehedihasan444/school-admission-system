import type { ReactNode } from "react"

interface SectionHeadingProps {
  id: string
  title: string
  /** Buttons or filters shown on the right. */
  children?: ReactNode
}

export function SectionHeading({ id, title, children }: SectionHeadingProps) {
  return (
    <div className="flex items-center justify-between gap-3">
      <h2 id={id} className="text-lg font-semibold tracking-tight">
        {title}
      </h2>
      {children}
    </div>
  )
}
