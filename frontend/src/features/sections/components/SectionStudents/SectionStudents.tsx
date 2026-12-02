import { NativeSelect, NativeSelectOption } from "@/components/ui/native-select"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { useChangeSection } from "@/features/sections/hooks/useChangeSection"
import { useClassStudents } from "@/features/sections/hooks/useClassStudents"
import { useSections } from "@/features/sections/hooks/useSections"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"

interface SectionStudentsProps {
  classId: string
}

export function SectionStudents({ classId }: SectionStudentsProps) {
  const studentsQuery = useClassStudents(classId)
  const { data: sections = [] } = useSections(classId)
  const change = useChangeSection()

  return (
    <section
      className="flex flex-col gap-4"
      aria-labelledby="section-students-heading"
    >
      <SectionHeading
        id="section-students-heading"
        title={messages.sections.studentsHeading}
      />

      {change.error ? <InlineError error={change.error} /> : null}

      <QueryResult query={studentsQuery}>
        {(students) => (
          <ListCard
            isEmpty={students.length === 0}
            emptyMessage={messages.sections.noStudents}
          >
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>{messages.profile.fullName}</TableHead>
                  <TableHead>{messages.sections.name}</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {students.map((student) => (
                  <TableRow key={student.id}>
                    <TableCell>
                      <div className="font-medium">{student.fullName}</div>
                      <div className="font-mono text-xs text-muted-foreground">
                        {student.studentId}
                      </div>
                    </TableCell>
                    <TableCell>
                      <NativeSelect
                        className="w-32 sm:w-48"
                        aria-label={`${messages.sections.name}: ${student.fullName}`}
                        disabled={change.isPending}
                        value={student.sectionId ?? ""}
                        onChange={(event) =>
                          change.mutate({
                            studentId: student.id,
                            from: student.sectionId,
                            to: event.target.value || null,
                          })
                        }
                      >
                        <NativeSelectOption value="">
                          {messages.sections.unassigned}
                        </NativeSelectOption>
                        {sections.map(({ id, name }) => (
                          <NativeSelectOption key={id} value={id}>
                            {name}
                          </NativeSelectOption>
                        ))}
                      </NativeSelect>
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
