import type { ReactNode } from "react"

import { useMySections } from "@/features/sections/hooks/useMySections"
import { SelectScope } from "@/shared/components/SelectScope"
import { messages } from "@/shared/i18n/messages.bn"

interface MySectionPickerProps {
  children: (sectionId: string) => ReactNode
}

/** Offers a teacher the sections they have in their routine. */
export function MySectionPicker({ children }: MySectionPickerProps) {
  return (
    <SelectScope
      id="my-section-picker"
      label={messages.sections.name}
      emptyMessage={messages.sections.noneTaught}
      query={useMySections()}
      getLabel={({ className, name }) => `${className} (${name})`}
    >
      {({ id }) => children(id)}
    </SelectScope>
  )
}
