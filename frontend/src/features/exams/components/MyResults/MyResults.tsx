import { ResultCard } from "@/features/exams/components/ResultCard"
import { useMyResults } from "@/features/exams/hooks/useMyResults"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"

export function MyResults() {
  return (
    <section
      className="flex flex-col gap-4"
      aria-labelledby="my-results-heading"
    >
      <SectionHeading
        id="my-results-heading"
        title={messages.results.myHeading}
      />
      <QueryResult query={useMyResults()}>
        {(exams) =>
          exams.length === 0 ? (
            <ListCard isEmpty emptyMessage={messages.results.empty}>
              {null}
            </ListCard>
          ) : (
            <div className="grid items-start gap-4 lg:grid-cols-2">
              {exams.map((exam) => (
                <ResultCard key={exam.examId} exam={exam} />
              ))}
            </div>
          )
        }
      </QueryResult>
    </section>
  )
}
