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

export interface MySubject {
  id: string
  name: string
  classId: string
  className: string
}
