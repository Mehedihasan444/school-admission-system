import { Button } from "@/components/ui/button"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import type { Teacher } from "@/features/teachers/model/types"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn } from "@/shared/lib/format"

interface TeacherTableProps {
  teachers: Teacher[]
  onEdit: (teacher: Teacher) => void
}

export function TeacherTable({ teachers, onEdit }: TeacherTableProps) {
  return (
    <Table>
      <TableHeader>
        <TableRow>
          <TableHead>{messages.profile.fullName}</TableHead>
          <TableHead>{messages.teachers.subject}</TableHead>
          <TableHead>{messages.teachers.phone}</TableHead>
          <TableHead>{messages.teachers.joinedOn}</TableHead>
          <TableHead>
            <span className="sr-only">{messages.profile.edit}</span>
          </TableHead>
        </TableRow>
      </TableHeader>
      <TableBody>
        {teachers.map((teacher) => (
          <TableRow key={teacher.id}>
            <TableCell>
              <div className="font-medium">{teacher.fullName}</div>
              <div className="text-xs text-muted-foreground">
                {teacher.email}
              </div>
            </TableCell>
            <TableCell>{teacher.subject ?? "—"}</TableCell>
            <TableCell>{teacher.phone ?? "—"}</TableCell>
            <TableCell>
              {teacher.joinedOn ? formatDateBn(teacher.joinedOn) : "—"}
            </TableCell>
            <TableCell className="text-right">
              <Button
                type="button"
                variant="outline"
                size="sm"
                aria-label={`${messages.profile.edit}: ${teacher.fullName}`}
                onClick={() => onEdit(teacher)}
              >
                {messages.profile.edit}
              </Button>
            </TableCell>
          </TableRow>
        ))}
      </TableBody>
    </Table>
  )
}
