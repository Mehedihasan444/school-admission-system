export const WEEK_DAYS = [
  "SUNDAY",
  "MONDAY",
  "TUESDAY",
  "WEDNESDAY",
  "THURSDAY",
  "FRIDAY",
  "SATURDAY",
] as const

export type WeekDay = (typeof WEEK_DAYS)[number]

export interface Period {
  id: string
  day: WeekDay
  startsAt: string
  endsAt: string
  subjectId: string
  subjectName: string
  teacherId: string
  teacherName: string
  sectionId: string
  sectionName: string
  className: string
}

export interface PeriodInput {
  subjectId: string
  day: WeekDay
  startsAt: string
  endsAt: string
}
