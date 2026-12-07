import type { ReactNode } from "react"

import { useSections } from "@/features/sections/hooks/useSections"
import { SelectScope } from "@/shared/components/SelectScope"
import { messages } from "@/shared/i18n/messages.bn"

interface SectionPickerProps {
  classId: string
  children: (sectionId: string) => ReactNode
}

export function SectionPicker({ classId, children }: SectionPickerProps) {
  return (
    <SelectScope
      id="section-picker"
      label={messages.sections.name}
      emptyMessage={messages.sections.createFirst}
      query={useSections(classId)}
      getLabel={({ name }) => name}
    >
      {({ id }) => children(id)}
    </SelectScope>
  )
}
