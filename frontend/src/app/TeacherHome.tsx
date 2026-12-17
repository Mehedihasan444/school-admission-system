import {
  CalendarDays,
  ClipboardCheck,
  FileText,
  IdCard,
  Megaphone,
  School,
  Users,
} from "lucide-react"
import { AppShell } from "@/app/layout/AppShell"
import type { PageGroup } from "@/app/layout/pages"
import { AttendanceSheet } from "@/features/attendance"
import { ClassGrid } from "@/features/classes"
import { ExamPicker, MarksSheet } from "@/features/exams"
import { NoticeBoard } from "@/features/notices"
import { MyRoutine } from "@/features/routine"
import { MySectionPicker } from "@/features/sections"
import { StudentList } from "@/features/students"
import { MySubjectPicker } from "@/features/subjects"
import { MyTeacherProfile } from "@/features/teachers"
import type { SessionUser } from "@/shared/api/session"
import { messages } from "@/shared/i18n/messages.bn"

const groups: PageGroup[] = [
  {
    pages: [
      {
        path: "/notices",
        label: messages.tabs.notices,
        icon: Megaphone,
        content: <NoticeBoard />,
      },
      {
        path: "/routine",
        label: messages.tabs.routine,
        icon: CalendarDays,
        content: <MyRoutine viewer="teacher" />,
      },
      {
        path: "/attendance",
        label: messages.tabs.attendance,
        icon: ClipboardCheck,
        content: (
          <MySectionPicker>
            {(sectionId) => (
              <AttendanceSheet key={sectionId} sectionId={sectionId} />
            )}
          </MySectionPicker>
        ),
      },
      {
        path: "/exams",
        label: messages.tabs.exams,
        icon: FileText,
        content: (
          <MySubjectPicker>
            {(subject) => (
              <ExamPicker key={subject.classId} classId={subject.classId}>
                {(exam) => <MarksSheet exam={exam} subjectId={subject.id} />}
              </ExamPicker>
            )}
          </MySubjectPicker>
        ),
      },
    ],
  },
  {
    label: messages.layout.groups.school,
    pages: [
      {
        path: "/classes",
        label: messages.tabs.classes,
        icon: School,
        content: <ClassGrid />,
      },
      {
        path: "/students",
        label: messages.tabs.students,
        icon: Users,
        content: <StudentList />,
      },
      {
        path: "/profile",
        label: messages.tabs.profile,
        icon: IdCard,
        content: <MyTeacherProfile />,
      },
    ],
  },
]

export function TeacherHome({ user }: { user: SessionUser }) {
  return <AppShell user={user} groups={groups} />
}
