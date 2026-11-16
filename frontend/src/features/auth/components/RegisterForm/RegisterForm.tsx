import { useState, type FormEvent } from "react"

import { Button } from "@/components/ui/button"
import type { RegisterInput } from "@/features/auth/api/authApi"
import { useRegister } from "@/features/auth/hooks/useRegister"
import {
  validateAccount,
  type FieldErrors,
} from "@/features/auth/model/accountValidation"
import {
  isValidStudentId,
  normalizeStudentId,
} from "@/features/auth/model/studentId"
import { FormField } from "@/shared/components/FormField"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

const EMPTY: RegisterInput = {
  fullName: "",
  studentId: "",
  email: "",
  password: "",
}

function validate(input: RegisterInput): FieldErrors<RegisterInput> {
  const errors: FieldErrors<RegisterInput> = validateAccount(input)
  if (!isValidStudentId(input.studentId)) {
    errors.studentId = messages.auth.studentIdInvalid
  }
  return errors
}

export function RegisterForm() {
  const [input, setInput] = useState(EMPTY)
  const [errors, setErrors] = useState<FieldErrors<RegisterInput>>({})
  const mutation = useRegister()

  const setField = (field: keyof RegisterInput) => (value: string) => {
    setInput((current) => ({ ...current, [field]: value }))
    setErrors((current) => ({ ...current, [field]: undefined }))
  }

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    const nextErrors = validate(input)
    setErrors(nextErrors)
    if (Object.keys(nextErrors).length === 0) {
      mutation.mutate({
        fullName: input.fullName.trim(),
        email: input.email.trim(),
        password: input.password,
        studentId: normalizeStudentId(input.studentId),
      })
    }
  }

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-4" noValidate>
      <FormField
        id="register-name"
        autoComplete="name"
        label={messages.auth.fullNameLabel}
        placeholder={messages.auth.fullNamePlaceholder}
        value={input.fullName}
        error={errors.fullName}
        onValueChange={setField("fullName")}
      />
      <FormField
        id="register-student-id"
        inputMode="numeric"
        autoComplete="off"
        className="font-mono tracking-wide"
        label={messages.auth.studentIdLabel}
        placeholder={messages.auth.studentIdPlaceholder}
        value={input.studentId}
        error={errors.studentId}
        onValueChange={setField("studentId")}
      />
      <FormField
        id="register-email"
        type="email"
        autoComplete="username"
        label={messages.auth.emailLabel}
        placeholder={messages.auth.emailPlaceholder}
        value={input.email}
        error={errors.email}
        onValueChange={setField("email")}
      />
      <FormField
        id="register-password"
        type="password"
        autoComplete="new-password"
        label={messages.auth.passwordLabel}
        hint={messages.auth.passwordHint}
        value={input.password}
        error={errors.password}
        onValueChange={setField("password")}
      />

      {mutation.error ? <InlineError error={mutation.error} /> : null}

      <Button
        type="submit"
        disabled={mutation.isPending}
        className="h-9 font-medium"
      >
        {mutation.isPending
          ? messages.auth.registering
          : messages.auth.register}
      </Button>
    </form>
  )
}
