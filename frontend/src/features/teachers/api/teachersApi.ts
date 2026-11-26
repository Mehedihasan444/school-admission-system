import type {
  Teacher,
  TeacherFilter,
  TeacherInput,
} from "@/features/teachers/model/types"
import { api } from "@/shared/api/httpClient"
import { PAGE_SIZE, toQueryString, type Paged } from "@/shared/api/paging"

export function listTeachers(filter: TeacherFilter): Promise<Paged<Teacher>> {
  const query = toQueryString({ ...filter, pageSize: PAGE_SIZE })
  return api<Paged<Teacher>>(`/teachers?${query}`)
}

export function updateTeacher(
  id: string,
  input: TeacherInput
): Promise<Teacher> {
  return api<Teacher>(`/teachers/${id}`, {
    method: "PUT",
    body: JSON.stringify(input),
  })
}

export function getMyProfile(): Promise<Teacher> {
  return api<Teacher>("/me/teacher")
}
