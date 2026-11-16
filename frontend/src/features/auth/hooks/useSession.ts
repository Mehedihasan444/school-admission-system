import { useSyncExternalStore } from "react"

import {
  getSession,
  subscribeToSession,
  type Session,
} from "@/shared/api/session"

export function useSession(): Session | null {
  return useSyncExternalStore(subscribeToSession, getSession)
}
