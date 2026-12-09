import { useState } from "react"

import { Button } from "@/components/ui/button"
import { ExamDialog } from "@/features/exams/components/ExamDialog"
import { ExamTable } from "@/features/exams/components/ExamTable"
import { useDeleteExam } from "@/features/exams/hooks/useDeleteExam"
import { useExams } from "@/features/exams/hooks/useExams"
import { useSetPublished } from "@/features/exams/hooks/useSetPublished"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"

interface ExamPanelProps {
  classId: string
}

export function ExamPanel({ classId }: ExamPanelProps) {
  const [isAdding, setIsAdding] = useState(false)
  const examsQuery = useExams(classId)
  const publication = useSetPublished()
  const deletion = useDeleteExam()
  const error = publication.error ?? deletion.error

  return (
    <section className="flex flex-col gap-4" aria-labelledby="exams-heading">
      <SectionHeading id="exams-heading" title={messages.exams.heading}>
        <Button type="button" size="sm" onClick={() => setIsAdding(true)}>
          {messages.exams.add}
        </Button>
      </SectionHeading>

      {error ? <InlineError error={error} /> : null}

      <QueryResult query={examsQuery}>
        {(exams) => (
          <ListCard
            isEmpty={exams.length === 0}
            emptyMessage={messages.exams.empty}
          >
            <ExamTable
              exams={exams}
              isBusy={publication.isPending || deletion.isPending}
              onTogglePublished={({ id, isPublished }) => {
                deletion.reset()
                publication.mutate({ id, isPublished: !isPublished })
              }}
              onDelete={({ id }) => {
                publication.reset()
                deletion.mutate(id)
              }}
            />
          </ListCard>
        )}
      </QueryResult>

      {isAdding ? (
        <ExamDialog classId={classId} onClose={() => setIsAdding(false)} />
      ) : null}
    </section>
  )
}
