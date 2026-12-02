import { Button } from "@/components/ui/button"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { formatClasses } from "@/features/students/model/formatClasses"
import type { Student } from "@/features/students/model/types"
import { messages } from "@/shared/i18n/messages.bn"

interface StudentTableProps {
  students: Student[]
  /** Leave out for people who may only read. */
  onEdit?: (student: Student) => void
}

export function StudentTable({ students, onEdit }: StudentTableProps) {
  return (
    <Table>
      <TableHeader>
        <TableRow>
          <TableHead>{messages.profile.fullName}</TableHead>
          <TableHead>{messages.students.studentId}</TableHead>
          <TableHead>{messages.students.classes}</TableHead>
          <TableHead>{messages.students.guardian}</TableHead>
          {onEdit ? (
            <TableHead>
              <span className="sr-only">{messages.profile.edit}</span>
            </TableHead>
          ) : null}
        </TableRow>
      </TableHeader>
      <TableBody>
        {students.map((student) => (
          <TableRow key={student.id}>
            <TableCell>
              <div className="font-medium">{student.fullName}</div>
              <div className="text-xs text-muted-foreground">
                {student.email}
              </div>
            </TableCell>
            <TableCell className="font-mono">{student.studentId}</TableCell>
            <TableCell>{formatClasses(student.classes)}</TableCell>
            <TableCell>
              <div>{student.guardianName ?? "—"}</div>
              <div className="text-xs text-muted-foreground">
                {student.guardianPhone}
              </div>
            </TableCell>
            {onEdit ? (
              <TableCell className="text-right">
                <Button
                  type="button"
                  variant="outline"
                  size="sm"
                  aria-label={`${messages.profile.edit}: ${student.fullName}`}
                  onClick={() => onEdit(student)}
                >
                  {messages.profile.edit}
                </Button>
              </TableCell>
            ) : null}
          </TableRow>
        ))}
      </TableBody>
    </Table>
  )
}
