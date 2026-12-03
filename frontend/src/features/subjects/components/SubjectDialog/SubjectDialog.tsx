import { useState } from "react"

import { useSaveSubject } from "@/features/subjects/hooks/useSaveSubject"
import type { Subject } from "@/features/subjects/model/types"
import { useAllTeachers } from "@/features/teachers"
import { EditDialog } from "@/shared/components/EditDialog"
import { FormField } from "@/shared/components/FormField"
import { FormSelect } from "@/shared/components/FormSelect"
import { messages } from "@/shared/i18n/messages.bn"
import { getNameError } from "@/shared/lib/profileValidation"

interface SubjectDialogProps {
  classId: string
  /** Leave out to create a new subject. */
  subject?: Subject
  onClose: () => void
}

export function SubjectDialog({
  classId,
  subject,
  onClose,
}: SubjectDialogProps) {
  const [name, setName] = useState(subject?.name ?? "")
  const [teacherId, setTeacherId] = useState(subject?.teacherId ?? "")
  const [isSubmitted, setIsSubmitted] = useState(false)
  const teachersQuery = useAllTeachers()
  const mutation = useSaveSubject(classId, subject?.id)
  const nameError = getNameError(name)

  const handleSubmit = () => {
    setIsSubmitted(true)
    if (!nameError) {
      mutation.mutate(
        { name: name.trim(), teacherId: teacherId || null },
        { onSuccess: onClose }
      )
    }
  }

  return (
    <EditDialog
      title={subject ? messages.subjects.edit : messages.subjects.add}
      description={messages.subjects.hint}
      isSaving={mutation.isPending || teachersQuery.isPending}
      error={mutation.error ?? teachersQuery.error}
      onSubmit={handleSubmit}
      onClose={onClose}
    >
      <FormField
        id="subject-name"
        label={messages.subjects.name}
        value={name}
        maxLength={100}
        error={isSubmitted ? nameError : undefined}
        onValueChange={setName}
      />
      <FormSelect
        id="subject-teacher"
        label={messages.subjects.teacher}
        value={teacherId}
        placeholder={messages.subjects.noTeacher}
        options={(teachersQuery.data ?? []).map((teacher) => ({
          value: teacher.id,
          label: teacher.fullName,
        }))}
        onValueChange={setTeacherId}
      />
    </EditDialog>
  )
}
