import { messages } from "@/shared/i18n/messages.bn"

export function LoadingScreen() {
  return (
    <p
      className="flex min-h-svh items-center justify-center text-sm text-muted-foreground"
      role="status"
    >
      {messages.auth.restoring}
    </p>
  )
}
