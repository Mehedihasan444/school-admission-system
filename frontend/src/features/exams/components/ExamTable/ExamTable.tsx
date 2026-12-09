import { Trash2 } from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import type { Exam } from "@/features/exams/model/types"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn, formatNumberBn } from "@/shared/lib/format"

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
    <Table>
      <TableHeader>
        <TableRow>
          <TableHead>{messages.exams.name}</TableHead>
          <TableHead>{messages.exams.heldOn}</TableHead>
          <TableHead>{messages.exams.fullMarks}</TableHead>
          <TableHead>{messages.exams.state}</TableHead>
          <TableHead>
            <span className="sr-only">{messages.list.actions}</span>
          </TableHead>
        </TableRow>
      </TableHeader>
      <TableBody>
        {exams.map((exam) => {
          const toggleLabel = exam.isPublished
            ? messages.exams.unpublish
            : messages.exams.publish

          return (
            <TableRow key={exam.id}>
              <TableCell className="font-medium">{exam.name}</TableCell>
              <TableCell>{formatDateBn(exam.heldOn)}</TableCell>
              <TableCell>{formatNumberBn(exam.fullMarks)}</TableCell>
              <TableCell>
                <Badge variant={exam.isPublished ? "default" : "outline"}>
                  {exam.isPublished
                    ? messages.exams.published
                    : messages.exams.draft}
                </Badge>
              </TableCell>
              <TableCell>
                <div className="flex justify-end gap-2">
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
              </TableCell>
            </TableRow>
          )
        })}
      </TableBody>
    </Table>
  )
}
