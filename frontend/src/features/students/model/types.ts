export interface Student {
  id: string
  studentId: string
  fullName: string
  email: string
  dateOfBirth: string | null
  guardianName: string | null
  guardianPhone: string | null
  address: string | null
  admittedAt: string
  classes: { id: string; name: string }[]
}

export interface StudentInput {
  fullName: string
  dateOfBirth: string | null
  guardianName: string
  guardianPhone: string
  address: string
}

export interface StudentFilter {
  search: string
  classId: string
  page: number
}
