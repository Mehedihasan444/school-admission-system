import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import type { MyExam } from "@/features/exams/model/types"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn, formatNumberBn } from "@/shared/lib/format"

interface ResultCardProps {
  exam: MyExam
}

export function ResultCard({ exam }: ResultCardProps) {
  const { result } = exam

  return (
    <article className="overflow-hidden rounded-xl border bg-card shadow-xs">
      <div className="flex items-start justify-between gap-4 border-b p-4">
        <div className="min-w-0">
          <h3 className="text-base font-semibold tracking-tight">
            {exam.name}
          </h3>
          <p className="text-xs text-muted-foreground">
            {exam.className}, {formatDateBn(exam.heldOn)}
          </p>
        </div>
        <div className="shrink-0 text-right">
          <div className="text-2xl font-bold">{result.grade}</div>
          <div className="text-xs text-muted-foreground">
            {messages.results.gpa} {formatNumberBn(result.gpa)}
          </div>
        </div>
      </div>
      <Table>
        <TableHeader>
          <TableRow>
            <TableHead>{messages.subjects.name}</TableHead>
            <TableHead>
              {messages.marks.score} ({formatNumberBn(exam.fullMarks)})
            </TableHead>
            <TableHead>{messages.results.grade}</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {result.subjects.map(({ subject, score, grade }) => (
            <TableRow key={subject}>
              <TableCell>{subject}</TableCell>
              <TableCell>{formatNumberBn(score)}</TableCell>
              <TableCell>{grade}</TableCell>
            </TableRow>
          ))}
          <TableRow className="font-medium">
            <TableCell>{messages.results.total}</TableCell>
            <TableCell>{formatNumberBn(result.total)}</TableCell>
            <TableCell />
          </TableRow>
        </TableBody>
      </Table>
    </article>
  )
}
