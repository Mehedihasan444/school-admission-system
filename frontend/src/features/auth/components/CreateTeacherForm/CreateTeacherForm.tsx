import { useState, type FormEvent } from "react"
import { CheckCircle2, UserPlus } from "lucide-react"

import { Button } from "@/components/ui/button"
import { useCreateTeacher } from "@/features/auth/hooks/useCreateTeacher"
import {
  validateAccount,
  type AccountInput,
  type FieldErrors,
} from "@/features/auth/model/accountValidation"
import { FormField } from "@/shared/components/FormField"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

const EMPTY: AccountInput = { fullName: "", email: "", password: "" }

export function CreateTeacherForm() {
  const [input, setInput] = useState(EMPTY)
  const [errors, setErrors] = useState<FieldErrors<AccountInput>>({})
  const mutation = useCreateTeacher()

  const setField = (field: keyof AccountInput) => (value: string) => {
    setInput((current) => ({ ...current, [field]: value }))
    setErrors((current) => ({ ...current, [field]: undefined }))
    mutation.reset()
  }

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    const nextErrors = validateAccount(input)
    setErrors(nextErrors)
    if (Object.keys(nextErrors).length > 0) {
      return
    }
    mutation.mutate(
      {
        fullName: input.fullName.trim(),
        email: input.email.trim(),
        password: input.password,
      },
      { onSuccess: () => setInput(EMPTY) }
    )
  }

  return (
    <div className="rounded-xl border bg-card p-5 shadow-xs transition-shadow hover:shadow-sm">
      <div className="flex flex-col gap-1 border-b pb-4">
        <div className="flex items-center gap-2">
          <UserPlus className="size-4 text-primary" aria-hidden="true" />
          <h2 className="text-base font-semibold tracking-tight text-foreground">
            {messages.createTeacher.heading}
          </h2>
        </div>
        <p className="text-xs text-muted-foreground">
          {messages.createTeacher.description}
        </p>
      </div>

      <form
        onSubmit={handleSubmit}
        className="mt-4 flex flex-col gap-4"
        noValidate
      >
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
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
        </div>

        <Button
          type="submit"
          disabled={mutation.isPending}
          className="h-9 px-4 font-medium sm:self-end"
        >
          {mutation.isPending
            ? messages.createTeacher.submitting
            : messages.createTeacher.submit}
        </Button>

        {mutation.error ? <InlineError error={mutation.error} /> : null}

        {mutation.isSuccess ? (
          <div
            className="flex items-center gap-1.5 text-xs font-medium text-emerald-600"
            role="status"
          >
            <CheckCircle2 className="size-3.5" />
            <span>{messages.createTeacher.success}</span>
          </div>
        ) : null}
      </form>
    </div>
  )
}
