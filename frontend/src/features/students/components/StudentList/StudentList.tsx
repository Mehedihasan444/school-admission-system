import { useState } from "react"

import { Input } from "@/components/ui/input"
import { NativeSelect, NativeSelectOption } from "@/components/ui/native-select"
import { useClasses } from "@/features/classes"
import { EditStudentDialog } from "@/features/students/components/EditStudentDialog"
import { StudentTable } from "@/features/students/components/StudentTable"
import { useStudents } from "@/features/students/hooks/useStudents"
import type { Student } from "@/features/students/model/types"
import { PagedList } from "@/shared/components/PagedList"
import { useDebouncedValue } from "@/shared/hooks/useDebouncedValue"
import { messages } from "@/shared/i18n/messages.bn"

interface StudentListProps {
  canEdit?: boolean
}

export function StudentList({ canEdit = false }: StudentListProps) {
  const [search, setSearch] = useState("")
  const [classId, setClassId] = useState("")
  const [page, setPage] = useState(1)
  const [editing, setEditing] = useState<Student | null>(null)
  const classesQuery = useClasses()
  const studentsQuery = useStudents({
    search: useDebouncedValue(search),
    classId,
    page,
  })

  return (
    <section className="flex flex-col gap-4" aria-labelledby="students-heading">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <h2
          id="students-heading"
          className="text-lg font-semibold tracking-tight"
        >
          {messages.students.heading}
        </h2>
        <div className="flex flex-col gap-2 sm:flex-row">
          <Input
            type="search"
            className="h-9 bg-card sm:w-64"
            aria-label={messages.students.search}
            placeholder={messages.students.search}
            value={search}
            onChange={(event) => {
              setSearch(event.target.value)
              setPage(1)
            }}
          />
          <NativeSelect
            className="w-full sm:w-48"
            aria-label={messages.students.classFilter}
            value={classId}
            onChange={(event) => {
              setClassId(event.target.value)
              setPage(1)
            }}
          >
            <NativeSelectOption value="">
              {messages.students.allClasses}
            </NativeSelectOption>
            {classesQuery.data?.map((item) => (
              <NativeSelectOption key={item.id} value={item.id}>
                {item.name}
              </NativeSelectOption>
            ))}
          </NativeSelect>
        </div>
      </div>

      <PagedList
        query={studentsQuery}
        emptyMessage={messages.students.empty}
        onPageChange={setPage}
      >
        {(students) => (
          <StudentTable
            students={students}
            onEdit={canEdit ? setEditing : undefined}
          />
        )}
      </PagedList>

      {editing ? (
        <EditStudentDialog
          key={editing.id}
          student={editing}
          onClose={() => setEditing(null)}
        />
      ) : null}
    </section>
  )
}
