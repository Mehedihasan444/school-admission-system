export interface Fee {
  id: string
  classId: string
  title: string
  amount: number
  dueOn: string
  studentCount: number
  paidCount: number
}

export interface FeeInput {
  title: string
  amount: number
  dueOn: string
}

export interface Payment {
  receiptNo: number
  paidAt: string
}

export interface FeeStudent {
  studentId: string
  fullName: string
  studentNumber: string
  payment: Payment | null
}

export interface MyFee {
  id: string
  title: string
  className: string
  amount: number
  dueOn: string
  isOverdue: boolean
  payment: Payment | null
}
