import type { ReactNode } from "react"

import { useExams } from "@/features/exams/hooks/useExams"
import type { Exam } from "@/features/exams/model/types"
import { SelectScope } from "@/shared/components/SelectScope"
import { messages } from "@/shared/i18n/messages.bn"

interface ExamPickerProps {
  classId: string
  children: (exam: Exam) => ReactNode
}

export function ExamPicker({ classId, children }: ExamPickerProps) {
  return (
    <SelectScope
      id="exam-picker"
      label={messages.exams.name}
      emptyMessage={messages.exams.noExams}
      query={useExams(classId)}
      getLabel={({ name }) => name}
    >
      {children}
    </SelectScope>
  )
}
