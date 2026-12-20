import { useState } from "react"

import { useCreateTeacher } from "@/features/auth/hooks/useCreateTeacher"
import {
  validateAccount,
  type AccountInput,
} from "@/features/auth/model/accountValidation"
import { EditDialog } from "@/shared/components/EditDialog"
import { FormField } from "@/shared/components/FormField"
import { messages } from "@/shared/i18n/messages.bn"

interface CreateTeacherDialogProps {
  onClose: () => void
}

export function CreateTeacherDialog({ onClose }: CreateTeacherDialogProps) {
  const [input, setInput] = useState<AccountInput>({
    fullName: "",
    email: "",
    password: "",
  })
  const [isSubmitted, setIsSubmitted] = useState(false)
  const mutation = useCreateTeacher()
  const errors = isSubmitted ? validateAccount(input) : {}

  const setField = (field: keyof AccountInput) => (value: string) =>
    setInput((current) => ({ ...current, [field]: value }))

  const handleSubmit = () => {
    setIsSubmitted(true)
    if (Object.keys(validateAccount(input)).length === 0) {
      mutation.mutate(
        {
          ...input,
          fullName: input.fullName.trim(),
          email: input.email.trim(),
        },
        { onSuccess: onClose }
      )
    }
  }

  return (
    <EditDialog
      title={messages.createTeacher.heading}
      description={messages.createTeacher.description}
      isSaving={mutation.isPending}
      error={mutation.error}
      onSubmit={handleSubmit}
      onClose={onClose}
    >
      <FormField
        id="teacher-name"
        autoComplete="off"
        label={messages.createTeacher.fullNameLabel}
        placeholder={messages.createTeacher.fullNamePlaceholder}
        value={input.fullName}
        error={errors.fullName}
        onValueChange={setField("fullName")}
      />
      <FormField
        id="teacher-email"
        type="email"
        autoComplete="off"
        label={messages.auth.emailLabel}
        placeholder={messages.auth.emailPlaceholder}
        value={input.email}
        error={errors.email}
        onValueChange={setField("email")}
      />
      <FormField
        id="teacher-password"
        type="password"
        autoComplete="new-password"
        label={messages.auth.passwordLabel}
        hint={messages.auth.passwordHint}
        value={input.password}
        error={errors.password}
        onValueChange={setField("password")}
      />
    </EditDialog>
  )
}
