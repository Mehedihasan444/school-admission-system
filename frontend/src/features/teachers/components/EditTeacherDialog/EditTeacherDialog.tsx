import { useState } from "react"

import { useUpdateTeacher } from "@/features/teachers/hooks/useUpdateTeacher"
import type { Teacher } from "@/features/teachers/model/types"
import { EditDialog } from "@/shared/components/EditDialog"
import { FormField } from "@/shared/components/FormField"
import { messages } from "@/shared/i18n/messages.bn"
import {
  getNameError,
  getPhoneError,
  normalizePhone,
} from "@/shared/lib/profileValidation"

interface EditTeacherDialogProps {
  teacher: Teacher
  onClose: () => void
}

export function EditTeacherDialog({
  teacher,
  onClose,
}: EditTeacherDialogProps) {
  const [input, setInput] = useState({
    fullName: teacher.fullName,
    phone: teacher.phone ?? "",
    subject: teacher.subject ?? "",
    joinedOn: teacher.joinedOn ?? "",
  })
  const [isSubmitted, setIsSubmitted] = useState(false)
  const mutation = useUpdateTeacher(teacher.id)

  const nameError = getNameError(input.fullName)
  const phoneError = getPhoneError(input.phone)

  const setField = (field: keyof typeof input) => (value: string) =>
    setInput((current) => ({ ...current, [field]: value }))

  const handleSubmit = () => {
    setIsSubmitted(true)
    if (nameError || phoneError) {
      return
    }
    mutation.mutate(
      {
        ...input,
        phone: normalizePhone(input.phone),
        joinedOn: input.joinedOn || null,
      },
      { onSuccess: onClose }
    )
  }

  return (
    <EditDialog
      title={messages.teachers.editHeading}
      description={teacher.email}
      isSaving={mutation.isPending}
      error={mutation.error}
      onSubmit={handleSubmit}
      onClose={onClose}
    >
      <FormField
        id="edit-teacher-name"
        label={messages.profile.fullName}
        value={input.fullName}
        error={isSubmitted ? nameError : undefined}
        onValueChange={setField("fullName")}
      />
      <FormField
        id="edit-teacher-phone"
        type="tel"
        label={messages.teachers.phone}
        placeholder={messages.profile.phonePlaceholder}
        value={input.phone}
        error={isSubmitted ? phoneError : undefined}
        onValueChange={setField("phone")}
      />
      <FormField
        id="edit-teacher-subject"
        label={messages.teachers.subject}
        value={input.subject}
        onValueChange={setField("subject")}
      />
      <FormField
        id="edit-teacher-joined-on"
        type="date"
        label={messages.teachers.joinedOn}
        value={input.joinedOn}
        onValueChange={setField("joinedOn")}
      />
    </EditDialog>
  )
}
