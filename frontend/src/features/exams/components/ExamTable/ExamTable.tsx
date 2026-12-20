import { Trash2 } from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import type { Exam } from "@/features/exams/model/types"
import { DataTable, type DataColumn } from "@/shared/components/DataTable"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn, formatNumberBn } from "@/shared/lib/format"

const columns: DataColumn<Exam>[] = [
  {
    header: messages.exams.name,
    cell: ({ name }) => <span className="font-medium">{name}</span>,
  },
  { header: messages.exams.heldOn, cell: ({ heldOn }) => formatDateBn(heldOn) },
  {
    header: messages.exams.fullMarks,
    cell: ({ fullMarks }) => formatNumberBn(fullMarks),
  },
  {
    header: messages.exams.state,
    cell: ({ isPublished }) => (
      <Badge variant={isPublished ? "default" : "outline"}>
        {isPublished ? messages.exams.published : messages.exams.draft}
      </Badge>
    ),
  },
]

interface ExamTableProps {
  exams: Exam[]
  isBusy: boolean
  onTogglePublished: (exam: Exam) => void
  onDelete: (exam: Exam) => void
}

export function ExamTable({
  exams,
  isBusy,
  onTogglePublished,
  onDelete,
}: ExamTableProps) {
  return (
    <DataTable
      columns={[
        ...columns,
        {
          header: messages.list.actions,
          isAction: true,
          cell: (exam) => {
            const toggleLabel = exam.isPublished
              ? messages.exams.unpublish
              : messages.exams.publish
            return (
              <div className="flex gap-2 md:justify-end">
                <Button
                  type="button"
                  variant="outline"
                  size="sm"
                  disabled={isBusy}
                  aria-label={`${toggleLabel}: ${exam.name}`}
                  onClick={() => onTogglePublished(exam)}
                >
                  {toggleLabel}
                </Button>
                <Button
                  type="button"
                  variant="outline"
                  size="icon-sm"
                  disabled={isBusy}
                  aria-label={`${messages.list.delete}: ${exam.name}`}
                  onClick={() => onDelete(exam)}
                >
                  <Trash2 aria-hidden="true" />
                </Button>
              </div>
            )
          },
        },
      ]}
      rows={exams}
      getKey={({ id }) => id}
    />
  )
}
