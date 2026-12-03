import type { Period, PeriodInput } from "@/features/routine/model/types"
import { api } from "@/shared/api/httpClient"

export function getSectionRoutine(sectionId: string): Promise<Period[]> {
  return api<Period[]>(`/sections/${sectionId}/routine`)
}

export function addPeriod(
  sectionId: string,
  input: PeriodInput
): Promise<Period> {
  return api<Period>(`/sections/${sectionId}/routine`, {
    method: "POST",
    body: JSON.stringify(input),
  })
}

export function removePeriod(id: string): Promise<void> {
  return api<void>(`/routine/${id}`, { method: "DELETE" })
}

export function getMyRoutine(): Promise<Period[]> {
  return api<Period[]>("/me/routine")
}
