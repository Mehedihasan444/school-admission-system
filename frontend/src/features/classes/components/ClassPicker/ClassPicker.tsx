import type { ReactNode } from "react"

import { useClasses } from "@/features/classes/hooks/useClasses"
import { SelectScope } from "@/shared/components/SelectScope"
import { messages } from "@/shared/i18n/messages.bn"

interface ClassPickerProps {
  children: (classId: string) => ReactNode
}

export function ClassPicker({ children }: ClassPickerProps) {
  return (
    <SelectScope
      id="class-picker"
      label={messages.classes.name}
      emptyMessage={messages.classes.empty}
      query={useClasses()}
      getLabel={({ name }) => name}
    >
      {({ id }) => children(id)}
    </SelectScope>
  )
}
