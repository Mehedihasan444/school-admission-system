import { useState } from "react"

import { Button } from "@/components/ui/button"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { SubjectDialog } from "@/features/subjects/components/SubjectDialog"
import { useDeleteSubject } from "@/features/subjects/hooks/useDeleteSubject"
import { useSubjects } from "@/features/subjects/hooks/useSubjects"
import type { Subject } from "@/features/subjects/model/types"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { RowActions } from "@/shared/components/RowActions"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"

interface SubjectPanelProps {
  classId: string
}

export function SubjectPanel({ classId }: SubjectPanelProps) {
  const [editing, setEditing] = useState<Subject | "new" | null>(null)
  const subjectsQuery = useSubjects(classId)
  const deletion = useDeleteSubject()

  return (
    <section className="flex flex-col gap-4" aria-labelledby="subjects-heading">
      <SectionHeading id="subjects-heading" title={messages.subjects.heading}>
        <Button type="button" size="sm" onClick={() => setEditing("new")}>
          {messages.subjects.add}
        </Button>
      </SectionHeading>

      {deletion.error ? <InlineError error={deletion.error} /> : null}

      <QueryResult query={subjectsQuery}>
        {(subjects) => (
          <ListCard
            isEmpty={subjects.length === 0}
            emptyMessage={messages.subjects.empty}
          >
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>{messages.subjects.name}</TableHead>
                  <TableHead>{messages.subjects.teacher}</TableHead>
                  <TableHead>
                    <span className="sr-only">{messages.list.actions}</span>
                  </TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {subjects.map((subject) => (
                  <TableRow key={subject.id}>
                    <TableCell className="font-medium">
                      {subject.name}
                    </TableCell>
                    <TableCell>{subject.teacherName ?? "—"}</TableCell>
                    <TableCell>
                      <RowActions
                        name={subject.name}
                        isDeleting={deletion.isPending}
                        onEdit={() => setEditing(subject)}
                        onDelete={() => deletion.mutate(subject.id)}
                      />
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </ListCard>
        )}
      </QueryResult>

      {editing ? (
        <SubjectDialog
          classId={classId}
          subject={editing === "new" ? undefined : editing}
          onClose={() => setEditing(null)}
        />
      ) : null}
    </section>
  )
}
