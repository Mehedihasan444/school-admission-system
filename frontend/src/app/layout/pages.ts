import type { ReactNode } from "react"
import type { LucideIcon } from "lucide-react"

export interface AppPage {
  path: string
  label: string
  icon: LucideIcon
  content: ReactNode
}

export interface PageGroup {
  /** Left out for the pages at the top of the menu. */
  label?: string
  pages: AppPage[]
}
