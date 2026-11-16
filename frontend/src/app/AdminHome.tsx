import { CreateTeacherForm } from "@/features/auth"
import { ClassGrid, CreateClassForm } from "@/features/classes"

export function AdminHome() {
  return (
    <>
      <CreateClassForm />
      <CreateTeacherForm />
      <ClassGrid />
    </>
  )
}
