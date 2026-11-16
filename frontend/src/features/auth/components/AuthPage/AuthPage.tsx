import { useState } from "react"
import { UserRound } from "lucide-react"

import { Button } from "@/components/ui/button"
import { LoginForm } from "@/features/auth/components/LoginForm"
import { RegisterForm } from "@/features/auth/components/RegisterForm"
import { messages } from "@/shared/i18n/messages.bn"

export function AuthPage() {
  const [isRegistering, setIsRegistering] = useState(false)

  return (
    <section
      className="mx-auto w-full max-w-md rounded-xl border bg-card p-5 shadow-xs"
      aria-labelledby="auth-heading"
    >
      <div className="mb-4 flex flex-col gap-1 border-b pb-4">
        <div className="flex items-center gap-2">
          <UserRound className="size-4 text-primary" aria-hidden="true" />
          <h2
            id="auth-heading"
            className="text-base font-semibold tracking-tight text-foreground"
          >
            {isRegistering
              ? messages.auth.registerHeading
              : messages.auth.loginHeading}
          </h2>
        </div>
        <p className="text-xs text-muted-foreground">
          {isRegistering
            ? messages.auth.registerDescription
            : messages.auth.loginDescription}
        </p>
      </div>

      {isRegistering ? <RegisterForm /> : <LoginForm />}

      <Button
        type="button"
        variant="link"
        className="mt-3 w-full"
        onClick={() => setIsRegistering((current) => !current)}
      >
        {isRegistering
          ? messages.auth.switchToLogin
          : messages.auth.switchToRegister}
      </Button>
    </section>
  )
}
