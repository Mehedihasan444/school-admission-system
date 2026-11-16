import { api } from "@/shared/api/httpClient"
import type { Hold, MyHold } from "@/features/holds/model/types"

export function applyHold(classId: string): Promise<Hold> {
  return api<Hold>(`/classes/${classId}/holds`, {
    method: "POST",
  })
}

export function getHold(holdId: string): Promise<Hold> {
  return api<Hold>(`/holds/${holdId}`)
}

export function confirmHold(holdId: string): Promise<void> {
  return api<void>(`/holds/${holdId}/confirm`, {
    method: "POST",
  })
}

export function cancelHold(holdId: string): Promise<void> {
  return api<void>(`/holds/${holdId}`, {
    method: "DELETE",
  })
}

export function listMyHolds(): Promise<MyHold[]> {
  return api<MyHold[]>("/me/holds")
}
