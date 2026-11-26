import { HomeTabs } from "@/app/HomeTabs"
import { CreateTeacherForm } from "@/features/auth"
import { ClassGrid, CreateClassForm } from "@/features/classes"
import { StudentList } from "@/features/students"
import { TeacherList } from "@/features/teachers"
import { messages } from "@/shared/i18n/messages.bn"

export function AdminHome() {
  return (
    <HomeTabs
      tabs={[
        {
          id: "classes",
          label: messages.tabs.classes,
          content: (
            <>
              <CreateClassForm />
              <ClassGrid />
            </>
          ),
        },
        {
          id: "students",
          label: messages.tabs.students,
          content: <StudentList canEdit />,
        },
        {
          id: "teachers",
          label: messages.tabs.teachers,
          content: (
            <>
              <CreateTeacherForm />
              <TeacherList />
            </>
          ),
        },
      ]}
    />
  )
}
