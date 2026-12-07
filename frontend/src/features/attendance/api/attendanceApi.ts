import type {
  AttendanceEntry,
  AttendanceRow,
  MyAttendance,
} from "@/features/attendance/model/types"
import { api } from "@/shared/api/httpClient"

export function getAttendance(
  sectionId: string,
  date: string
): Promise<AttendanceRow[]> {
  return api<AttendanceRow[]>(`/sections/${sectionId}/attendance/${date}`)
}

export function markAttendance(
  sectionId: string,
  date: string,
  entries: AttendanceEntry[]
): Promise<void> {
  return api<void>(`/sections/${sectionId}/attendance/${date}`, {
    method: "PUT",
    body: JSON.stringify({ entries }),
  })
}

export function getMyAttendance(): Promise<MyAttendance> {
  return api<MyAttendance>("/me/attendance")
}
