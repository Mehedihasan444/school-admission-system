import { useState } from "react"

import { Button } from "@/components/ui/button"
import { AddPeriodDialog } from "@/features/routine/components/AddPeriodDialog"
import { WeekRoutine } from "@/features/routine/components/WeekRoutine"
import { useRemovePeriod } from "@/features/routine/hooks/useRemovePeriod"
import { useSectionRoutine } from "@/features/routine/hooks/useSectionRoutine"
import type { PeriodForm } from "@/features/routine/model/periodForm"
import { InlineError } from "@/shared/components/InlineError"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"

const EMPTY_FORM: PeriodForm = {
  subjectId: "",
  day: "SUNDAY",
  startsAt: "",
  endsAt: "",
}

interface RoutineEditorProps {
  classId: string
  sectionId: string
}

export function RoutineEditor({ classId, sectionId }: RoutineEditorProps) {
  const [isAdding, setIsAdding] = useState(false)
  const [nextForm, setNextForm] = useState(EMPTY_FORM)
  const routineQuery = useSectionRoutine(sectionId)
  const removal = useRemovePeriod()

  const handleAdded = ({ day, endsAt }: PeriodForm) => {
    // The next period usually starts when this one ends.
    setNextForm({ ...EMPTY_FORM, day, startsAt: endsAt })
    setIsAdding(false)
  }

  return (
    <section className="flex flex-col gap-4" aria-labelledby="routine-heading">
      <SectionHeading id="routine-heading" title={messages.routine.heading}>
        <Button type="button" size="sm" onClick={() => setIsAdding(true)}>
          {messages.routine.add}
        </Button>
      </SectionHeading>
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
      {isAdding ? (
        <AddPeriodDialog
          classId={classId}
          sectionId={sectionId}
          initialForm={nextForm}
          onAdded={handleAdded}
          onClose={() => setIsAdding(false)}
        />
      ) : null}
    </section>
  )
}
