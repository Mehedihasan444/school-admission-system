import type { ReactNode } from "react"

/** Keeps the choices above a list side by side on wide screens. */
export function FilterField({ children }: { children: ReactNode }) {
  return <div className="sm:w-60!">{children}</div>
}
