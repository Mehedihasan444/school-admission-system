export interface Exam {
  id: string
  classId: string
  name: string
  heldOn: string
  fullMarks: number
  isPublished: boolean
}

export interface ExamInput {
  name: string
  heldOn: string
  fullMarks: number
}

export interface MarkRow {
  studentId: string
  fullName: string
  section: string | null
  score: number | null
}

export interface MarkEntry {
  studentId: string
  score: number
}

export interface ExamResult {
  total: number
  gpa: number
  grade: string
  subjects: { subject: string; score: number; grade: string }[]
}

export interface StudentResult {
  studentId: string
  fullName: string
  section: string | null
  result: ExamResult
}

export interface MyExam {
  examId: string
  name: string
  className: string
  heldOn: string
  fullMarks: number
  result: ExamResult
}
