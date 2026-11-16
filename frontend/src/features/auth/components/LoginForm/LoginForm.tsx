import { useState, type FormEvent } from "react"

import { Button } from "@/components/ui/button"
import type { LoginInput } from "@/features/auth/api/authApi"
import { useLogin } from "@/features/auth/hooks/useLogin"
import {
  isValidEmail,
  type FieldErrors,
} from "@/features/auth/model/accountValidation"
import { FormField } from "@/shared/components/FormField"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

function validate(input: LoginInput): FieldErrors<LoginInput> {
  const errors: FieldErrors<LoginInput> = {}
  if (!isValidEmail(input.email)) {
    errors.email = messages.auth.emailInvalid
  }
  if (input.password.length === 0) {
    errors.password = messages.auth.passwordRequired
  }
  return errors
}

export function LoginForm() {
  const [input, setInput] = useState<LoginInput>({ email: "", password: "" })
  const [errors, setErrors] = useState<FieldErrors<LoginInput>>({})
  const mutation = useLogin()

  const setField = (field: keyof LoginInput) => (value: string) => {
    setInput((current) => ({ ...current, [field]: value }))
    setErrors((current) => ({ ...current, [field]: undefined }))
  }

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    const nextErrors = validate(input)
    setErrors(nextErrors)
    if (Object.keys(nextErrors).length === 0) {
      mutation.mutate({ ...input, email: input.email.trim() })
    }
  }

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-4" noValidate>
      <FormField
        id="login-email"
        type="email"
        autoComplete="username"
        label={messages.auth.emailLabel}
        placeholder={messages.auth.emailPlaceholder}
        value={input.email}
        error={errors.email}
        onValueChange={setField("email")}
      />
      <FormField
        id="login-password"
        type="password"
        autoComplete="current-password"
        label={messages.auth.passwordLabel}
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
        {mutation.isPending ? messages.auth.loggingIn : messages.auth.login}
      </Button>
    </form>
  )
}
