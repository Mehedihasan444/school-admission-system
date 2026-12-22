import type { AccountInput } from "@/features/auth/model/accountValidation"
import { api } from "@/shared/api/httpClient"
import type { Session, SessionUser, UserRole } from "@/shared/api/session"

export interface LoginInput {
  email: string
  password: string
}

export interface RegisterInput extends AccountInput {
  studentId: string
}

export function login(input: LoginInput): Promise<Session> {
  return api<Session>("/auth/login", {
    method: "POST",
    body: JSON.stringify(input),
  })
}

export function listDemoRoles(): Promise<UserRole[]> {
  return api<UserRole[]>("/auth/demo")
}

export function loginAsDemo(role: UserRole): Promise<Session> {
  return api<Session>("/auth/demo", {
    method: "POST",
    body: JSON.stringify({ role }),
  })
}

export function register(input: RegisterInput): Promise<Session> {
  return api<Session>("/auth/register", {
    method: "POST",
    body: JSON.stringify(input),
  })
}

export function logout(): Promise<void> {
  return api<void>("/auth/logout", { method: "POST" })
}

export function createTeacher(input: AccountInput): Promise<SessionUser> {
  return api<SessionUser>("/users", {
    method: "POST",
    body: JSON.stringify({ ...input, role: "TEACHER" }),
  })
}
