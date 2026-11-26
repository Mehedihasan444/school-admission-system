export interface Teacher {
  id: string
  fullName: string
  email: string
  phone: string | null
  subject: string | null
  joinedOn: string | null
}

export interface TeacherInput {
  fullName: string
  phone: string
  subject: string
  joinedOn: string | null
}

export interface TeacherFilter {
  search: string
  page: number
}
