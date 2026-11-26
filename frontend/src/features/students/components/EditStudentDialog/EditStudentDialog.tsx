import { useState } from "react"

import { useUpdateStudent } from "@/features/students/hooks/useUpdateStudent"
import type { Student } from "@/features/students/model/types"
import { EditDialog } from "@/shared/components/EditDialog"
import { FormField } from "@/shared/components/FormField"
import { messages } from "@/shared/i18n/messages.bn"
import {
  getNameError,
  getPhoneError,
  normalizePhone,
} from "@/shared/lib/profileValidation"

interface EditStudentDialogProps {
  student: Student
  onClose: () => void
}

export function EditStudentDialog({
  student,
  onClose,
}: EditStudentDialogProps) {
  const [input, setInput] = useState({
    fullName: student.fullName,
    dateOfBirth: student.dateOfBirth ?? "",
    guardianName: student.guardianName ?? "",
    guardianPhone: student.guardianPhone ?? "",
    address: student.address ?? "",
  })
  const [isSubmitted, setIsSubmitted] = useState(false)
  const mutation = useUpdateStudent(student.id)

  const nameError = getNameError(input.fullName)
  const phoneError = getPhoneError(input.guardianPhone)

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
        dateOfBirth: input.dateOfBirth || null,
        guardianPhone: normalizePhone(input.guardianPhone),
      },
      { onSuccess: onClose }
    )
  }

  return (
    <EditDialog
      title={messages.students.editHeading}
      description={student.studentId}
      isSaving={mutation.isPending}
      error={mutation.error}
      onSubmit={handleSubmit}
      onClose={onClose}
    >
      <FormField
        id="student-name"
        label={messages.profile.fullName}
        value={input.fullName}
        error={isSubmitted ? nameError : undefined}
        onValueChange={setField("fullName")}
      />
      <FormField
        id="student-date-of-birth"
        type="date"
        label={messages.students.dateOfBirth}
        value={input.dateOfBirth}
        onValueChange={setField("dateOfBirth")}
      />
      <FormField
        id="student-guardian-name"
        label={messages.students.guardianName}
        value={input.guardianName}
        onValueChange={setField("guardianName")}
      />
      <FormField
        id="student-guardian-phone"
        type="tel"
        label={messages.students.guardianPhone}
        placeholder={messages.profile.phonePlaceholder}
        value={input.guardianPhone}
        error={isSubmitted ? phoneError : undefined}
        onValueChange={setField("guardianPhone")}
      />
      <FormField
        id="student-address"
        label={messages.students.address}
        value={input.address}
        onValueChange={setField("address")}
      />
    </EditDialog>
  )
}
