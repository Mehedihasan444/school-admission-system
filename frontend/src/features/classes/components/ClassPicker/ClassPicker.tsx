import { useState, type ReactNode } from "react"

import { useClasses } from "@/features/classes/hooks/useClasses"
import { FormSelect } from "@/shared/components/FormSelect"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { messages } from "@/shared/i18n/messages.bn"

interface ClassPickerProps {
  children: (classId: string) => ReactNode
}

/** Lets the user choose a class and renders the content for it. */
export function ClassPicker({ children }: ClassPickerProps) {
  const [selectedId, setSelectedId] = useState("")
  const classesQuery = useClasses()

  return (
    <QueryResult query={classesQuery}>
      {(classes) => {
        const classId = selectedId || classes[0]?.id
        if (!classId) {
          return (
            <ListCard isEmpty emptyMessage={messages.classes.empty}>
              {null}
            </ListCard>
          )
        }

        return (
          <>
            <div className="sm:w-64">
              <FormSelect
                id="class-picker"
                label={messages.classes.name}
                value={classId}
                options={classes.map(({ id, name }) => ({
                  value: id,
                  label: name,
                }))}
                onValueChange={setSelectedId}
              />
            </div>
            {children(classId)}
          </>
        )
      }}
    </QueryResult>
  )
}
