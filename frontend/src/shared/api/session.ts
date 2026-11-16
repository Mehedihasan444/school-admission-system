export type UserRole = "ADMIN" | "TEACHER" | "STUDENT"

export interface SessionUser {
  id: string
  fullName: string
  email: string
  role: UserRole
  studentId: string | null
}

export interface Session {
  accessToken: string
  expiresAt: string
  user: SessionUser
}

const listeners = new Set<() => void>()
let current: Session | null = null

/** The access token stays in memory, out of reach of anything that reads storage. */
export function getSession(): Session | null {
  return current
}

export function setSession(session: Session | null): void {
  current = session
  listeners.forEach((listener) => listener())
}

export function subscribeToSession(listener: () => void): () => void {
  listeners.add(listener)
  return () => listeners.delete(listener)
}
