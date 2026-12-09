import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { useExamResults } from "@/features/exams/hooks/useExamResults"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatNumberBn } from "@/shared/lib/format"

interface ExamResultsProps {
  examId: string
}

export function ExamResults({ examId }: ExamResultsProps) {
  return (
    <section className="flex flex-col gap-4" aria-labelledby="results-heading">
      <SectionHeading id="results-heading" title={messages.results.heading} />
      <QueryResult query={useExamResults(examId)}>
        {(rows) => (
          <ListCard
            isEmpty={rows.length === 0}
            emptyMessage={messages.results.empty}
          >
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>{messages.profile.fullName}</TableHead>
                  <TableHead>{messages.sections.name}</TableHead>
                  <TableHead>{messages.results.total}</TableHead>
                  <TableHead>{messages.results.gpa}</TableHead>
                  <TableHead>{messages.results.grade}</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {rows.map(({ studentId, fullName, section, result }) => (
                  <TableRow key={studentId}>
                    <TableCell className="font-medium">{fullName}</TableCell>
                    <TableCell>{section ?? "—"}</TableCell>
                    <TableCell>{formatNumberBn(result.total)}</TableCell>
                    <TableCell>{formatNumberBn(result.gpa)}</TableCell>
                    <TableCell className="font-medium">
                      {result.grade}
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </ListCard>
        )}
      </QueryResult>
    </section>
  )
}
