import { Button } from "@/components/ui/button"
import type { Teacher } from "@/features/teachers/model/types"
import { DataTable, type DataColumn } from "@/shared/components/DataTable"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn } from "@/shared/lib/format"

const columns: DataColumn<Teacher>[] = [
  {
    header: messages.profile.fullName,
    cell: ({ fullName, email }) => (
      <>
        <div className="font-medium">{fullName}</div>
        <div className="text-xs text-muted-foreground">{email}</div>
      </>
    ),
  },
  { header: messages.teachers.subject, cell: ({ subject }) => subject ?? "—" },
  { header: messages.teachers.phone, cell: ({ phone }) => phone ?? "—" },
  {
    header: messages.teachers.joinedOn,
    cell: ({ joinedOn }) => (joinedOn ? formatDateBn(joinedOn) : "—"),
  },
]

interface TeacherTableProps {
  teachers: Teacher[]
  onEdit: (teacher: Teacher) => void
}

export function TeacherTable({ teachers, onEdit }: TeacherTableProps) {
  return (
    <DataTable
      columns={[
        ...columns,
        {
          header: messages.profile.edit,
          isAction: true,
          cell: (teacher) => (
            <Button
              type="button"
              variant="outline"
              size="sm"
              aria-label={`${messages.profile.edit}: ${teacher.fullName}`}
              onClick={() => onEdit(teacher)}
            >
              {messages.profile.edit}
            </Button>
          ),
        },
      ]}
      rows={teachers}
      getKey={({ id }) => id}
    />
  )
}
