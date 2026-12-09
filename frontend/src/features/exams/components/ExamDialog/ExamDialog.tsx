import { useState } from "react"

import { useCreateExam } from "@/features/exams/hooks/useCreateExam"
import { EditDialog } from "@/shared/components/EditDialog"
import { FormField } from "@/shared/components/FormField"
import { messages } from "@/shared/i18n/messages.bn"
import { normalizeBanglaDigits } from "@/shared/lib/format"
import { getNameError } from "@/shared/lib/profileValidation"
import { getSchoolToday } from "@/shared/lib/schoolCalendar"

const MAX_FULL_MARKS = 1000

interface ExamDialogProps {
  classId: string
  onClose: () => void
}

export function ExamDialog({ classId, onClose }: ExamDialogProps) {
  const [name, setName] = useState("")
  const [heldOn, setHeldOn] = useState(getSchoolToday)
  const [fullMarks, setFullMarks] = useState("100")
  const [isSubmitted, setIsSubmitted] = useState(false)
  const mutation = useCreateExam(classId)

  const marks = Number(normalizeBanglaDigits(fullMarks.trim()) || Number.NaN)
  const errors = {
    name: getNameError(name),
    heldOn: heldOn ? undefined : messages.exams.dateRequired,
    fullMarks:
      Number.isInteger(marks) && marks >= 1 && marks <= MAX_FULL_MARKS
        ? undefined
        : messages.exams.fullMarksInvalid,
  }
  const shown = isSubmitted ? errors : undefined

  const handleSubmit = () => {
    setIsSubmitted(true)
    if (!errors.name && !errors.heldOn && !errors.fullMarks) {
      mutation.mutate(
        { name: name.trim(), heldOn, fullMarks: marks },
        { onSuccess: onClose }
      )
    }
  }

  return (
    <EditDialog
      title={messages.exams.add}
      description={messages.exams.hint}
      isSaving={mutation.isPending}
      error={mutation.error}
      onSubmit={handleSubmit}
      onClose={onClose}
    >
      <FormField
        id="exam-name"
        label={messages.exams.name}
        placeholder={messages.exams.namePlaceholder}
        value={name}
        maxLength={100}
        error={shown?.name}
        onValueChange={setName}
      />
      <FormField
        id="exam-held-on"
        type="date"
        label={messages.exams.heldOn}
        value={heldOn}
        error={shown?.heldOn}
        onValueChange={setHeldOn}
      />
      <FormField
        id="exam-full-marks"
        inputMode="numeric"
        label={messages.exams.fullMarks}
        value={fullMarks}
        error={shown?.fullMarks}
        onValueChange={setFullMarks}
      />
    </EditDialog>
  )
}
