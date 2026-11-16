import { LogOut } from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { useLogout } from "@/features/auth/hooks/useLogout"
import type { SessionUser } from "@/shared/api/session"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

interface UserMenuProps {
  user: SessionUser
}

export function UserMenu({ user }: UserMenuProps) {
  const mutation = useLogout()

  return (
    <div className="flex flex-col gap-2 sm:items-end">
      <div className="flex items-center gap-3">
        <span className="max-w-48 truncate text-sm font-medium text-foreground">
          {user.fullName}
        </span>
        <Badge variant="secondary">{messages.roles[user.role]}</Badge>
        <Button
          type="button"
          variant="outline"
          size="sm"
          disabled={mutation.isPending}
          onClick={() => mutation.mutate()}
        >
          <LogOut aria-hidden="true" />
          {messages.auth.logout}
        </Button>
      </div>
      {mutation.error ? <InlineError error={mutation.error} /> : null}
    </div>
  )
}
