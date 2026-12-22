import {
  GraduationCap,
  Presentation,
  ShieldCheck,
  type LucideIcon,
} from "lucide-react"

import { Button } from "@/components/ui/button"
import { useDemoLogin, useDemoRoles } from "@/features/auth/hooks/useDemoLogin"
import type { UserRole } from "@/shared/api/session"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

const icons: Record<UserRole, LucideIcon> = {
  ADMIN: ShieldCheck,
  TEACHER: Presentation,
  STUDENT: GraduationCap,
}

export function DemoLogin() {
  const { data: roles = [] } = useDemoRoles()
  const mutation = useDemoLogin()

  if (roles.length === 0) {
    return null
  }

  return (
    <section
      className="mt-5 flex flex-col gap-3 border-t pt-5"
      aria-labelledby="demo-heading"
    >
      <div className="flex flex-col gap-0.5">
        <h3 id="demo-heading" className="text-sm font-semibold">
          {messages.auth.demoHeading}
        </h3>
        <p className="text-sm text-muted-foreground">
          {messages.auth.demoDescription}
        </p>
      </div>

      <div className="grid grid-cols-3 gap-2">
        {roles.map((role) => {
          const Icon = icons[role]
          return (
            <Button
              key={role}
              type="button"
              variant="outline"
              className="h-11 bg-card px-2"
              disabled={mutation.isPending}
              onClick={() => mutation.mutate(role)}
            >
              <Icon aria-hidden="true" />
              {messages.roles[role]}
            </Button>
          )
        })}
      </div>

      {mutation.error ? <InlineError error={mutation.error} /> : null}
    </section>
  )
}
