export type NoticeAudience = "EVERYONE" | "TEACHERS" | "STUDENTS"

export interface Notice {
  id: string
  title: string
  body: string
  audience: NoticeAudience
  postedBy: string
  postedAt: string
}

export interface NoticeInput {
  title: string
  body: string
  audience: NoticeAudience
}
