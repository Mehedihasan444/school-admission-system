import { useState, type FormEvent } from "react"
import { CalendarPlus } from "lucide-react"

import { Button } from "@/components/ui/button"
import { useAddPeriod } from "@/features/routine/hooks/useAddPeriod"
import {
  toPeriodInput,
  validatePeriod,
  type PeriodForm,
} from "@/features/routine/model/periodForm"
import { WEEK_DAYS, type WeekDay } from "@/features/routine/model/types"
import { useSubjects } from "@/features/subjects"
import { FormField } from "@/shared/components/FormField"
import { FormSelect } from "@/shared/components/FormSelect"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

interface AddPeriodFormProps {
  classId: string
  sectionId: string
}

const dayOptions = WEEK_DAYS.map((day) => ({
  value: day,
  label: messages.days[day],
}))

export function AddPeriodForm({ classId, sectionId }: AddPeriodFormProps) {
  const [form, setForm] = useState<PeriodForm>({
    subjectId: "",
    day: "SUNDAY",
    startsAt: "",
    endsAt: "",
  })
  const [isSubmitted, setIsSubmitted] = useState(false)
  const subjectsQuery = useSubjects(classId)
  const mutation = useAddPeriod(sectionId)
  const errors = isSubmitted ? validatePeriod(form) : {}
  const error = mutation.error ?? subjectsQuery.error

  const update = (change: Partial<PeriodForm>) =>
    setForm((current) => ({ ...current, ...change }))

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setIsSubmitted(true)
    if (Object.keys(validatePeriod(form)).length > 0) {
      return
    }
    mutation.mutate(toPeriodInput(form), {
      onSuccess: () => {
        // The next period usually starts when this one ends.
        update({ subjectId: "", startsAt: form.endsAt, endsAt: "" })
        setIsSubmitted(false)
      },
    })
  }

  return (
    <div className="rounded-xl border bg-card p-5 shadow-xs">
      <div className="flex items-center gap-2 border-b pb-4">
        <CalendarPlus className="size-4 text-primary" aria-hidden="true" />
        <h2 className="text-base font-semibold tracking-tight text-foreground">
          {messages.routine.addHeading}
        </h2>
      </div>
      <form
        onSubmit={handleSubmit}
        className="mt-4 flex flex-col gap-4"
        noValidate
      >
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
          <FormSelect
            id="period-day"
            label={messages.routine.day}
            value={form.day}
            options={dayOptions}
            onValueChange={(day) => update({ day: day as WeekDay })}
          />
          <FormSelect
            id="period-subject"
            label={messages.subjects.name}
            value={form.subjectId}
            placeholder={messages.routine.chooseSubject}
            options={(subjectsQuery.data ?? []).map((subject) => ({
              value: subject.id,
              label: subject.name,
            }))}
            error={errors.subjectId}
            onValueChange={(subjectId) => update({ subjectId })}
          />
          <FormField
            id="period-starts-at"
            type="time"
            label={messages.routine.startsAt}
            value={form.startsAt}
            error={errors.startsAt}
            onValueChange={(startsAt) => update({ startsAt })}
          />
          <FormField
            id="period-ends-at"
            type="time"
            label={messages.routine.endsAt}
            value={form.endsAt}
            error={errors.endsAt}
            onValueChange={(endsAt) => update({ endsAt })}
          />
        </div>
        {error ? <InlineError error={error} /> : null}
        <Button
          type="submit"
          disabled={mutation.isPending}
          className="h-9 px-4 font-medium sm:self-end"
        >
          {mutation.isPending ? messages.routine.adding : messages.routine.add}
        </Button>
      </form>
    </div>
  )
}
