export interface Subject {
  id: string
  classId: string
  name: string
  teacherId: string | null
  teacherName: string | null
}

export interface SubjectInput {
  name: string
  teacherId: string | null
}
