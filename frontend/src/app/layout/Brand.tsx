import { GraduationCap } from "lucide-react"

import { messages } from "@/shared/i18n/messages.bn"

/** Logo and name, drawn for the dark board colour. */
export function Brand() {
  return (
    <div className="flex items-center gap-3 text-sidebar-foreground">
      <GraduationCap
        className="size-7 shrink-0 text-sidebar-primary"
        aria-hidden="true"
      />
      <span className="text-base leading-tight font-bold">
        {messages.appTitle}
      </span>
    </div>
  )
}
