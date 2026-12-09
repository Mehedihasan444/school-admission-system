import type { ReactNode } from "react"

import { useMySubjects } from "@/features/subjects/hooks/useMySubjects"
import type { MySubject } from "@/features/subjects/model/types"
import { SelectScope } from "@/shared/components/SelectScope"
import { messages } from "@/shared/i18n/messages.bn"

interface MySubjectPickerProps {
  children: (subject: MySubject) => ReactNode
}

/** Offers a teacher the subjects assigned to them. */
export function MySubjectPicker({ children }: MySubjectPickerProps) {
  return (
    <SelectScope
      id="my-subject-picker"
      label={messages.subjects.name}
      emptyMessage={messages.subjects.noneTaught}
      query={useMySubjects()}
      getLabel={({ className, name }) => `${name}, ${className}`}
    >
      {children}
    </SelectScope>
  )
}
