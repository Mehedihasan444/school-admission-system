import { MarksForm } from "@/features/exams/components/MarksForm"
import { useMarks } from "@/features/exams/hooks/useMarks"
import type { Exam } from "@/features/exams/model/types"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { messages } from "@/shared/i18n/messages.bn"

interface MarksSheetProps {
  exam: Exam
  subjectId: string
}

export function MarksSheet({ exam, subjectId }: MarksSheetProps) {
  return (
    <QueryResult query={useMarks(exam.id, subjectId)}>
      {(rows) =>
        rows.length === 0 ? (
          <ListCard isEmpty emptyMessage={messages.marks.noStudents}>
            {null}
          </ListCard>
        ) : (
          <MarksForm
            key={`${exam.id}-${subjectId}`}
            exam={exam}
            subjectId={subjectId}
            rows={rows}
          />
        )
      }
    </QueryResult>
  )
}
