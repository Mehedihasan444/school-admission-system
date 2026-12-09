import type {
  Exam,
  ExamInput,
  MarkEntry,
  MarkRow,
  MyExam,
  StudentResult,
} from "@/features/exams/model/types"
import { api } from "@/shared/api/httpClient"

export function listExams(classId: string): Promise<Exam[]> {
  return api<Exam[]>(`/classes/${classId}/exams`)
}

export function createExam(classId: string, input: ExamInput): Promise<Exam> {
  return api<Exam>(`/classes/${classId}/exams`, {
    method: "POST",
    body: JSON.stringify(input),
  })
}

export function deleteExam(id: string): Promise<void> {
  return api<void>(`/exams/${id}`, { method: "DELETE" })
}

export function setPublished(id: string, isPublished: boolean): Promise<void> {
  return api<void>(`/exams/${id}/publication`, {
    method: isPublished ? "PUT" : "DELETE",
  })
}

export function getMarks(
  examId: string,
  subjectId: string
): Promise<MarkRow[]> {
  return api<MarkRow[]>(`/exams/${examId}/subjects/${subjectId}/marks`)
}

export function enterMarks(
  examId: string,
  subjectId: string,
  entries: MarkEntry[]
): Promise<void> {
  return api<void>(`/exams/${examId}/subjects/${subjectId}/marks`, {
    method: "PUT",
    body: JSON.stringify({ entries }),
  })
}

export function getExamResults(examId: string): Promise<StudentResult[]> {
  return api<StudentResult[]>(`/exams/${examId}/results`)
}

export function getMyResults(): Promise<MyExam[]> {
  return api<MyExam[]>("/me/results")
}
