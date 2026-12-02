export interface EnrolledClass {
  id: string
  name: string
  section: string | null
}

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
  classes: EnrolledClass[]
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
