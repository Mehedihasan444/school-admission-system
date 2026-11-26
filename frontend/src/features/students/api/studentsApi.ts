import type {
  Student,
  StudentFilter,
  StudentInput,
} from "@/features/students/model/types"
import { isApiError } from "@/shared/api/ApiError"
import { api } from "@/shared/api/httpClient"
import { PAGE_SIZE, toQueryString, type Paged } from "@/shared/api/paging"

export function listStudents(filter: StudentFilter): Promise<Paged<Student>> {
  const query = toQueryString({ ...filter, pageSize: PAGE_SIZE })
  return api<Paged<Student>>(`/students?${query}`)
}

export function updateStudent(
  id: string,
  input: StudentInput
): Promise<Student> {
  return api<Student>(`/students/${id}`, {
    method: "PUT",
    body: JSON.stringify(input),
  })
}

/** Resolves to null while the student has no confirmed admission. */
export async function getMyProfile(): Promise<Student | null> {
  try {
    return await api<Student>("/me/student")
  } catch (error) {
    if (isApiError(error) && error.code === "STUDENT_NOT_FOUND") {
      return null
    }
    throw error
  }
}
