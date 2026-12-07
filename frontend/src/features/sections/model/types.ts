export interface Section {
  id: string
  classId: string
  name: string
  studentCount: number
}

export interface ClassStudent {
  id: string
  fullName: string
  studentId: string
  sectionId: string | null
}

export interface SectionChange {
  studentId: string
  from: string | null
  to: string | null
}

export interface MySection {
  id: string
  name: string
  className: string
}
