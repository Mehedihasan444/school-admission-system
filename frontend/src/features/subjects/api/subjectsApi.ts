import type {
  MySubject,
  Subject,
  SubjectInput,
} from "@/features/subjects/model/types"
import { api } from "@/shared/api/httpClient"

export function listSubjects(classId: string): Promise<Subject[]> {
  return api<Subject[]>(`/classes/${classId}/subjects`)
}

export function createSubject(
  classId: string,
  input: SubjectInput
): Promise<Subject> {
  return api<Subject>(`/classes/${classId}/subjects`, {
    method: "POST",
    body: JSON.stringify(input),
  })
}

export function updateSubject(
  id: string,
  input: SubjectInput
): Promise<Subject> {
  return api<Subject>(`/subjects/${id}`, {
    method: "PUT",
    body: JSON.stringify(input),
  })
}

export function deleteSubject(id: string): Promise<void> {
  return api<void>(`/subjects/${id}`, { method: "DELETE" })
}

export function listMySubjects(): Promise<MySubject[]> {
  return api<MySubject[]>("/me/subjects")
}
