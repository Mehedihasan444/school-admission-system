import { HomeTabs } from "@/app/HomeTabs"
import { ClassGrid } from "@/features/classes"
import { MyRoutine } from "@/features/routine"
import { StudentList } from "@/features/students"
import { MyTeacherProfile } from "@/features/teachers"
import { messages } from "@/shared/i18n/messages.bn"

export function TeacherHome() {
  return (
    <HomeTabs
      tabs={[
        {
          id: "classes",
          label: messages.tabs.classes,
          content: <ClassGrid />,
        },
        {
          id: "students",
          label: messages.tabs.students,
          content: <StudentList />,
        },
        {
          id: "routine",
          label: messages.tabs.routine,
          content: <MyRoutine viewer="teacher" />,
        },
        {
          id: "profile",
          label: messages.tabs.profile,
          content: <MyTeacherProfile />,
        },
      ]}
    />
  )
}
