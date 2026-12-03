import { useState } from "react"

import { AddPeriodForm } from "@/features/routine/components/AddPeriodForm"
import { WeekRoutine } from "@/features/routine/components/WeekRoutine"
import { useRemovePeriod } from "@/features/routine/hooks/useRemovePeriod"
import { useSectionRoutine } from "@/features/routine/hooks/useSectionRoutine"
import { useSections } from "@/features/sections"
import { FormSelect } from "@/shared/components/FormSelect"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { messages } from "@/shared/i18n/messages.bn"

interface SectionRoutineProps {
  classId: string
  sectionId: string
}

function SectionRoutine({ classId, sectionId }: SectionRoutineProps) {
  const routineQuery = useSectionRoutine(sectionId)
  const removal = useRemovePeriod()

  return (
    <>
      <AddPeriodForm classId={classId} sectionId={sectionId} />
      {removal.error ? <InlineError error={removal.error} /> : null}
      <QueryResult query={routineQuery}>
        {(periods) => (
          <WeekRoutine
            periods={periods}
            getDetail={(period) => period.teacherName}
            onRemove={(period) => removal.mutate(period.id)}
          />
        )}
      </QueryResult>
    </>
  )
}

interface RoutineEditorProps {
  classId: string
}

export function RoutineEditor({ classId }: RoutineEditorProps) {
  const [selectedId, setSelectedId] = useState("")
  const sectionsQuery = useSections(classId)

  return (
    <QueryResult query={sectionsQuery}>
      {(sections) => {
        const sectionId = selectedId || sections[0]?.id
        if (!sectionId) {
          return (
            <ListCard isEmpty emptyMessage={messages.routine.noSections}>
              {null}
            </ListCard>
          )
        }

        return (
          <>
            <div className="sm:w-64">
              <FormSelect
                id="routine-section"
                label={messages.sections.name}
                value={sectionId}
                options={sections.map(({ id, name }) => ({
                  value: id,
                  label: name,
                }))}
                onValueChange={setSelectedId}
              />
            </div>
            <SectionRoutine
              key={sectionId}
              classId={classId}
              sectionId={sectionId}
            />
          </>
        )
      }}
    </QueryResult>
  )
}
