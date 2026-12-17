import { LogOut } from "lucide-react"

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
    <div className="relative flex shrink-0 items-center gap-3">
      <div className="hidden max-w-52 text-right leading-tight sm:block">
        <p className="truncate text-sm font-semibold">{user.fullName}</p>
        <p className="text-xs text-muted-foreground">
          {messages.roles[user.role]}
        </p>
      </div>
      <Button
        type="button"
        variant="outline"
        className="h-10 px-3"
        disabled={mutation.isPending}
        onClick={() => mutation.mutate()}
      >
        <LogOut aria-hidden="true" />
        {messages.auth.logout}
      </Button>
      {mutation.error ? (
        <div className="absolute top-full right-0 mt-2 w-72">
          <InlineError error={mutation.error} />
        </div>
      ) : null}
    </div>
  )
}
