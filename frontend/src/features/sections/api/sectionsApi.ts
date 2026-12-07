import type {
  ClassStudent,
  MySection,
  Section,
  SectionChange,
} from "@/features/sections/model/types"
import { api } from "@/shared/api/httpClient"

export function listSections(classId: string): Promise<Section[]> {
  return api<Section[]>(`/classes/${classId}/sections`)
}

export function createSection(classId: string, name: string): Promise<Section> {
  return api<Section>(`/classes/${classId}/sections`, {
    method: "POST",
    body: JSON.stringify({ name }),
  })
}

export function renameSection(id: string, name: string): Promise<Section> {
  return api<Section>(`/sections/${id}`, {
    method: "PUT",
    body: JSON.stringify({ name }),
  })
}

export function deleteSection(id: string): Promise<void> {
  return api<void>(`/sections/${id}`, { method: "DELETE" })
}

export function listClassStudents(classId: string): Promise<ClassStudent[]> {
  return api<ClassStudent[]>(`/classes/${classId}/students`)
}

export async function changeSection({
  studentId,
  from,
  to,
}: SectionChange): Promise<void> {
  if (to) {
    await api<void>(`/sections/${to}/students/${studentId}`, { method: "PUT" })
  } else if (from) {
    await api<void>(`/sections/${from}/students/${studentId}`, {
      method: "DELETE",
    })
  }
}

export function listMySections(): Promise<MySection[]> {
  return api<MySection[]>("/me/sections")
}
