export const ATTENDANCE_STATUSES = ["PRESENT", "LATE", "ABSENT"] as const

export type AttendanceStatus = (typeof ATTENDANCE_STATUSES)[number]

export interface AttendanceRow {
  studentId: string
  fullName: string
  status: AttendanceStatus | null
}

export interface AttendanceEntry {
  studentId: string
  status: AttendanceStatus
}

export interface MyAttendanceDay {
  date: string
  status: AttendanceStatus
  className: string
  sectionName: string
}

export interface MyAttendance {
  present: number
  absent: number
  late: number
  recent: MyAttendanceDay[]
}
