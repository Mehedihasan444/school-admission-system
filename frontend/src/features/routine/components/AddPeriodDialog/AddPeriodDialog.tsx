import { useState } from "react"

import { useAddPeriod } from "@/features/routine/hooks/useAddPeriod"
import {
  toPeriodInput,
  validatePeriod,
  type PeriodForm,
} from "@/features/routine/model/periodForm"
import { WEEK_DAYS, type WeekDay } from "@/features/routine/model/types"
import { useSubjects } from "@/features/subjects"
import { EditDialog } from "@/shared/components/EditDialog"
import { FormField } from "@/shared/components/FormField"
import { FormSelect } from "@/shared/components/FormSelect"
import { messages } from "@/shared/i18n/messages.bn"

const dayOptions = WEEK_DAYS.map((day) => ({
  value: day,
  label: messages.days[day],
}))

interface AddPeriodDialogProps {
  classId: string
  sectionId: string
  initialForm: PeriodForm
  onAdded: (form: PeriodForm) => void
  onClose: () => void
}

export function AddPeriodDialog({
  classId,
  sectionId,
  initialForm,
  onAdded,
  onClose,
}: AddPeriodDialogProps) {
  const [form, setForm] = useState(initialForm)
  const [isSubmitted, setIsSubmitted] = useState(false)
  const subjectsQuery = useSubjects(classId)
  const mutation = useAddPeriod(sectionId)
  const errors = isSubmitted ? validatePeriod(form) : {}

  const update = (change: Partial<PeriodForm>) =>
    setForm((current) => ({ ...current, ...change }))

  const handleSubmit = () => {
    setIsSubmitted(true)
    if (Object.keys(validatePeriod(form)).length === 0) {
      mutation.mutate(toPeriodInput(form), { onSuccess: () => onAdded(form) })
    }
  }

  return (
    <EditDialog
      title={messages.routine.addHeading}
      description={messages.subjects.hint}
      isSaving={mutation.isPending}
      error={mutation.error ?? subjectsQuery.error}
      onSubmit={handleSubmit}
      onClose={onClose}
    >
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
      <div className="grid grid-cols-2 gap-4">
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
    </EditDialog>
  )
}
