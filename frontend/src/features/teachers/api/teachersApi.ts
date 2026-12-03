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

const MAX_PAGE_SIZE = 100

export async function listAllTeachers(): Promise<Teacher[]> {
  const teachers: Teacher[] = []
  for (let page = 1; ; page++) {
    const query = toQueryString({ page, pageSize: MAX_PAGE_SIZE })
    const { items, total } = await api<Paged<Teacher>>(`/teachers?${query}`)
    teachers.push(...items)
    if (items.length === 0 || teachers.length >= total) {
      return teachers
    }
  }
}
