import type { ReactNode } from "react"

import { useSubjects } from "@/features/subjects/hooks/useSubjects"
import { SelectScope } from "@/shared/components/SelectScope"
import { messages } from "@/shared/i18n/messages.bn"

interface SubjectPickerProps {
  classId: string
  children: (subjectId: string) => ReactNode
}

export function SubjectPicker({ classId, children }: SubjectPickerProps) {
  return (
    <SelectScope
      id="subject-picker"
      label={messages.subjects.name}
      emptyMessage={messages.subjects.empty}
      query={useSubjects(classId)}
      getLabel={({ name }) => name}
    >
      {({ id }) => children(id)}
    </SelectScope>
  )
}
