import type {
  Fee,
  FeeInput,
  FeeStudent,
  MyFee,
  Payment,
} from "@/features/fees/model/types"
import { api } from "@/shared/api/httpClient"

export function listFees(classId: string): Promise<Fee[]> {
  return api<Fee[]>(`/classes/${classId}/fees`)
}

export function createFee(classId: string, input: FeeInput): Promise<Fee> {
  return api<Fee>(`/classes/${classId}/fees`, {
    method: "POST",
    body: JSON.stringify(input),
  })
}

export function deleteFee(id: string): Promise<void> {
  return api<void>(`/fees/${id}`, { method: "DELETE" })
}

export function listFeeStudents(feeId: string): Promise<FeeStudent[]> {
  return api<FeeStudent[]>(`/fees/${feeId}/students`)
}

export function recordPayment(
  feeId: string,
  studentId: string
): Promise<Payment> {
  return api<Payment>(`/fees/${feeId}/payments`, {
    method: "POST",
    body: JSON.stringify({ studentId }),
  })
}

export function voidPayment(receiptNo: number): Promise<void> {
  return api<void>(`/payments/${receiptNo}`, { method: "DELETE" })
}

export function getMyFees(): Promise<MyFee[]> {
  return api<MyFee[]>("/me/fees")
}
