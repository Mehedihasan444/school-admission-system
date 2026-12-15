export interface Dashboard {
  classCount: number
  teacherCount: number
  studentCount: number
  totalSeats: number
  confirmedSeats: number
  attendanceToday: { present: number; late: number; absent: number }
  fees: { collected: number; outstanding: number }
}
