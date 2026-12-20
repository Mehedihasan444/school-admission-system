import { Button } from "@/components/ui/button"
import { formatClasses } from "@/features/students/model/formatClasses"
import type { Student } from "@/features/students/model/types"
import { DataTable, type DataColumn } from "@/shared/components/DataTable"
import { messages } from "@/shared/i18n/messages.bn"

const columns: DataColumn<Student>[] = [
  {
    header: messages.profile.fullName,
    cell: ({ fullName, email }) => (
      <>
        <div className="font-medium">{fullName}</div>
        <div className="text-xs text-muted-foreground">{email}</div>
      </>
    ),
  },
  {
    header: messages.students.studentId,
    cell: ({ studentId }) => <span className="tabular-nums">{studentId}</span>,
  },
  {
    header: messages.students.classes,
    cell: ({ classes }) => formatClasses(classes),
  },
  {
    header: messages.students.guardian,
    cell: ({ guardianName, guardianPhone }) => (
      <div>
        <div>{guardianName ?? "—"}</div>
        <div className="text-xs text-muted-foreground">{guardianPhone}</div>
      </div>
    ),
  },
]

function getEditColumn(
  onEdit: (student: Student) => void
): DataColumn<Student> {
  return {
    header: messages.profile.edit,
    isAction: true,
    cell: (student) => (
      <Button
        type="button"
        variant="outline"
        size="sm"
        aria-label={`${messages.profile.edit}: ${student.fullName}`}
        onClick={() => onEdit(student)}
      >
        {messages.profile.edit}
      </Button>
    ),
  }
}

interface StudentTableProps {
  students: Student[]
  /** Leave out for people who may only read. */
  onEdit?: (student: Student) => void
}

export function StudentTable({ students, onEdit }: StudentTableProps) {
  return (
    <DataTable
      columns={onEdit ? [...columns, getEditColumn(onEdit)] : columns}
      rows={students}
      getKey={({ id }) => id}
    />
  )
}
