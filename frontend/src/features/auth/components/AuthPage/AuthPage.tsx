import { useState } from "react"

import { Button } from "@/components/ui/button"
import { DemoLogin } from "@/features/auth/components/DemoLogin"
import { LoginForm } from "@/features/auth/components/LoginForm"
import { RegisterForm } from "@/features/auth/components/RegisterForm"
import { messages } from "@/shared/i18n/messages.bn"

export function AuthPage() {
  const [isRegistering, setIsRegistering] = useState(false)

  return (
    <section className="w-full max-w-sm" aria-labelledby="auth-heading">
      <div className="mb-6 flex flex-col gap-1.5">
        <h2 id="auth-heading" className="text-2xl font-bold">
          {isRegistering
            ? messages.auth.registerHeading
            : messages.auth.loginHeading}
        </h2>
        <p className="text-sm text-muted-foreground">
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

      {isRegistering ? null : <DemoLogin />}
    </section>
  )
}
