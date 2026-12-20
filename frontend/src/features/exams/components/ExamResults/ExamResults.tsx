import type { StudentResult } from "@/features/exams/model/types"
import { useExamResults } from "@/features/exams/hooks/useExamResults"
import { DataTable, type DataColumn } from "@/shared/components/DataTable"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatNumberBn } from "@/shared/lib/format"

const columns: DataColumn<StudentResult>[] = [
  {
    header: messages.profile.fullName,
    cell: ({ fullName }) => <span className="font-medium">{fullName}</span>,
  },
  { header: messages.sections.name, cell: ({ section }) => section ?? "—" },
  {
    header: messages.results.total,
    cell: ({ result }) => formatNumberBn(result.total),
  },
  {
    header: messages.results.gpa,
    cell: ({ result }) => formatNumberBn(result.gpa),
  },
  {
    header: messages.results.grade,
    cell: ({ result }) => <span className="font-medium">{result.grade}</span>,
  },
]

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
            <DataTable
              columns={columns}
              rows={rows}
              getKey={({ studentId }) => studentId}
            />
          </ListCard>
        )}
      </QueryResult>
    </section>
  )
}
