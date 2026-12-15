import type { Notice, NoticeInput } from "@/features/notices/model/types"
import { api } from "@/shared/api/httpClient"

export function listNotices(): Promise<Notice[]> {
  return api<Notice[]>("/notices")
}

export function postNotice(input: NoticeInput): Promise<Notice> {
  return api<Notice>("/notices", {
    method: "POST",
    body: JSON.stringify(input),
  })
}

export function deleteNotice(id: string): Promise<void> {
  return api<void>(`/notices/${id}`, { method: "DELETE" })
}
