import { useState, type ReactNode } from "react"

import { Input } from "@/components/ui/input"
import { EditTeacherDialog } from "@/features/teachers/components/EditTeacherDialog"
import { TeacherTable } from "@/features/teachers/components/TeacherTable"
import { useTeachers } from "@/features/teachers/hooks/useTeachers"
import type { Teacher } from "@/features/teachers/model/types"
import { PagedList } from "@/shared/components/PagedList"
import { useDebouncedValue } from "@/shared/hooks/useDebouncedValue"
import { messages } from "@/shared/i18n/messages.bn"

interface TeacherListProps {
  /** Button shown next to the search field. */
  action?: ReactNode
}

export function TeacherList({ action }: TeacherListProps) {
  const [search, setSearch] = useState("")
  const [page, setPage] = useState(1)
  const [editing, setEditing] = useState<Teacher | null>(null)
  const teachersQuery = useTeachers({
    search: useDebouncedValue(search),
    page,
  })

  return (
    <section className="flex flex-col gap-4" aria-labelledby="teachers-heading">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <h2
          id="teachers-heading"
          className="text-lg font-semibold tracking-tight"
        >
          {messages.teachers.heading}
        </h2>
        <div className="flex flex-col gap-2 sm:flex-row">
          <Input
            type="search"
            className="h-9 bg-card sm:w-64"
            aria-label={messages.teachers.search}
            placeholder={messages.teachers.search}
            value={search}
            onChange={(event) => {
              setSearch(event.target.value)
              setPage(1)
            }}
          />
          {action}
        </div>
      </div>

      <PagedList
        query={teachersQuery}
        emptyMessage={messages.teachers.empty}
        onPageChange={setPage}
      >
        {(teachers) => <TeacherTable teachers={teachers} onEdit={setEditing} />}
      </PagedList>

      {editing ? (
        <EditTeacherDialog
          key={editing.id}
          teacher={editing}
          onClose={() => setEditing(null)}
        />
      ) : null}
    </section>
  )
}
