import { useState, type FormEvent } from "react"

import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { useEnterMarks } from "@/features/exams/hooks/useEnterMarks"
import { parseScore } from "@/features/exams/model/score"
import type { Exam, MarkRow } from "@/features/exams/model/types"
import { InlineError } from "@/shared/components/InlineError"
import { SavedNote } from "@/shared/components/SavedNote"
import { messages } from "@/shared/i18n/messages.bn"
import { formatNumberBn } from "@/shared/lib/format"

interface MarksFormProps {
  exam: Exam
  subjectId: string
  rows: MarkRow[]
}

export function MarksForm({ exam, subjectId, rows }: MarksFormProps) {
  const [changes, setChanges] = useState<Record<string, string>>({})
  const mutation = useEnterMarks(exam.id, subjectId)

  const entries = Object.entries(changes)
    .filter(([, text]) => text.trim() !== "")
    .map(([studentId, text]) => ({
      studentId,
      score: parseScore(text, exam.fullMarks),
    }))
  const validEntries = entries.flatMap(({ studentId, score }) =>
    score === null ? [] : [{ studentId, score }]
  )
  const hasInvalid = validEntries.length < entries.length

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    mutation.mutate(validEntries, { onSuccess: () => setChanges({}) })
  }

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-4" noValidate>
      <div className="overflow-hidden rounded-xl border bg-card shadow-xs">
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead>{messages.profile.fullName}</TableHead>
              <TableHead>
                {messages.marks.score} ({formatNumberBn(exam.fullMarks)})
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {rows.map((row) => {
              const text = changes[row.studentId] ?? String(row.score ?? "")
              return (
                <TableRow key={row.studentId}>
                  <TableCell className="whitespace-normal">
                    <div className="font-medium">{row.fullName}</div>
                    <div className="text-xs text-muted-foreground">
                      {row.section}
                    </div>
                  </TableCell>
                  <TableCell>
                    <Input
                      className="h-9 w-24"
                      inputMode="decimal"
                      aria-label={`${messages.marks.score}: ${row.fullName}`}
                      aria-invalid={
                        text.trim() !== "" &&
                        parseScore(text, exam.fullMarks) === null
                      }
                      disabled={exam.isPublished}
                      value={text}
                      onChange={(event) => {
                        const { value } = event.target
                        setChanges((current) => ({
                          ...current,
                          [row.studentId]: value,
                        }))
                        mutation.reset()
                      }}
                    />
                  </TableCell>
                </TableRow>
              )
            })}
          </TableBody>
        </Table>
      </div>

      {hasInvalid ? <InlineError message={messages.marks.invalid} /> : null}
      {mutation.error ? <InlineError error={mutation.error} /> : null}
      {mutation.isSuccess ? <SavedNote message={messages.marks.saved} /> : null}

      {exam.isPublished ? (
        <p className="text-sm text-muted-foreground">{messages.marks.locked}</p>
      ) : (
        <Button
          type="submit"
          className="sm:self-end"
          disabled={
            validEntries.length === 0 || hasInvalid || mutation.isPending
          }
        >
          {mutation.isPending ? messages.profile.saving : messages.profile.save}
        </Button>
      )}
    </form>
  )
}
