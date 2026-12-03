import { WeekRoutine } from "@/features/routine/components/WeekRoutine"
import { useMyRoutine } from "@/features/routine/hooks/useMyRoutine"
import type { Period } from "@/features/routine/model/types"
import { QueryResult } from "@/shared/components/QueryResult"
import { messages } from "@/shared/i18n/messages.bn"

interface MyRoutineProps {
  viewer: "student" | "teacher"
}

function getClassLabel(period: Period): string {
  return `${period.className} (${period.sectionName})`
}

/** A student without a routine yet sees nothing; a teacher sees an empty list. */
export function MyRoutine({ viewer }: MyRoutineProps) {
  const routineQuery = useMyRoutine()

  if (
    viewer === "student" &&
    !routineQuery.error &&
    !routineQuery.data?.length
  ) {
    return null
  }

  return (
    <section
      className="flex flex-col gap-4"
      aria-label={messages.routine.myHeading}
    >
      <h2 className="text-lg font-semibold tracking-tight">
        {messages.routine.myHeading}
      </h2>
      <QueryResult query={routineQuery}>
        {(periods) => (
          <WeekRoutine
            periods={periods}
            getDetail={(period) =>
              viewer === "teacher"
                ? getClassLabel(period)
                : `${period.teacherName} · ${getClassLabel(period)}`
            }
          />
        )}
      </QueryResult>
    </section>
  )
}
