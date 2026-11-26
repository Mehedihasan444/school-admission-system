export const PAGE_SIZE = 20

export interface Paged<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
}

export function toQueryString(
  params: Record<string, string | number | null>
): string {
  const query = new URLSearchParams()
  for (const [name, value] of Object.entries(params)) {
    if (value !== null && value !== "") {
      query.set(name, String(value))
    }
  }
  return query.toString()
}
