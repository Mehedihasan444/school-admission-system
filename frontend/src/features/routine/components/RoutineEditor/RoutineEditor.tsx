import { AddPeriodForm } from "@/features/routine/components/AddPeriodForm"
import { WeekRoutine } from "@/features/routine/components/WeekRoutine"
import { useRemovePeriod } from "@/features/routine/hooks/useRemovePeriod"
import { useSectionRoutine } from "@/features/routine/hooks/useSectionRoutine"
import { InlineError } from "@/shared/components/InlineError"
import { QueryResult } from "@/shared/components/QueryResult"

interface RoutineEditorProps {
  classId: string
  sectionId: string
}

export function RoutineEditor({ classId, sectionId }: RoutineEditorProps) {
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
