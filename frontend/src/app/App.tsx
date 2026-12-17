import type { ComponentType } from "react"

import { AdminHome } from "@/app/AdminHome"
import { LoginPage } from "@/app/LoginPage"
import { StudentHome } from "@/app/StudentHome"
import { TeacherHome } from "@/app/TeacherHome"
import { LoadingScreen } from "@/app/layout/LoadingScreen"
import { Button } from "@/components/ui/button"
import { useRestoreSession, useSession } from "@/features/auth"
import type { SessionUser, UserRole } from "@/shared/api/session"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

const homeByRole: Record<UserRole, ComponentType<{ user: SessionUser }>> = {
  ADMIN: AdminHome,
  TEACHER: TeacherHome,
  STUDENT: StudentHome,
}

export function App() {
  const session = useSession()
  const { state, retry } = useRestoreSession()

  if (session) {
    const Home = homeByRole[session.user.role]
    return <Home key={session.user.id} user={session.user} />
  }

  if (state.status === "pending") {
    return <LoadingScreen />
  }

  if (state.status === "failed") {
    return (
      <main className="mx-auto flex min-h-svh max-w-md flex-col items-start justify-center gap-3 px-4">
        <InlineError error={state.error} />
        <Button variant="outline" size="sm" onClick={retry}>
          {messages.retry}
        </Button>
      </main>
    )
  }

  return <LoginPage />
}

export default App
