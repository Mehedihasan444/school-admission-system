import type { ComponentType } from "react"
import { GraduationCap } from "lucide-react"

import { AdminHome } from "@/app/AdminHome"
import { StudentHome } from "@/app/StudentHome"
import { TeacherHome } from "@/app/TeacherHome"
import { Button } from "@/components/ui/button"
import {
  AuthPage,
  UserMenu,
  useRestoreSession,
  useSession,
} from "@/features/auth"
import type { UserRole } from "@/shared/api/session"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

const homeByRole: Record<UserRole, ComponentType> = {
  ADMIN: AdminHome,
  TEACHER: TeacherHome,
  STUDENT: StudentHome,
}

function Content() {
  const session = useSession()
  const { state, retry } = useRestoreSession()

  if (session) {
    const Home = homeByRole[session.user.role]
    return <Home key={session.user.id} />
  }

  if (state.status === "pending") {
    return (
      <p className="text-center text-sm text-muted-foreground" role="status">
        {messages.auth.restoring}
      </p>
    )
  }

  if (state.status === "failed") {
    return (
      <div className="flex flex-col items-start gap-3">
        <InlineError error={state.error} />
        <Button variant="outline" size="sm" onClick={retry}>
          {messages.retry}
        </Button>
      </div>
    )
  }

  return <AuthPage />
}

export function App() {
  const session = useSession()

  return (
    <div className="mx-auto flex min-h-svh w-full max-w-6xl flex-col gap-6 px-4 py-8 sm:px-6">
      <header className="flex flex-col gap-4 border-b pb-5 sm:flex-row sm:items-center sm:justify-between">
        <div className="flex items-center gap-3.5">
          <div className="flex size-11 items-center justify-center rounded-xl bg-primary text-primary-foreground shadow-sm">
            <GraduationCap className="size-6" />
          </div>
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-foreground">
              {messages.appTitle}
            </h1>
            <p className="text-xs text-muted-foreground sm:text-sm">
              {messages.appSubtitle}
            </p>
          </div>
        </div>
        {session ? <UserMenu user={session.user} /> : null}
      </header>

      <Content />
    </div>
  )
}

export default App
