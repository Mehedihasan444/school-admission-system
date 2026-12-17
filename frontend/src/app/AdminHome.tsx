import {
  CalendarDays,
  ClipboardCheck,
  FileText,
  LayoutDashboard,
  LayoutGrid,
  Megaphone,
  School,
  UserRound,
  Users,
  Wallet,
} from "lucide-react"
import { Fragment } from "react"

import { ClassExams } from "@/app/ClassExams"
import { AppShell } from "@/app/layout/AppShell"
import type { PageGroup } from "@/app/layout/pages"
import { AttendanceSheet } from "@/features/attendance"
import { CreateTeacherForm } from "@/features/auth"
import { ClassGrid, ClassPicker, CreateClassForm } from "@/features/classes"
import { DashboardPanel } from "@/features/dashboard"
import { FeePanel, FeePayments, FeePicker } from "@/features/fees"
import { NoticeBoard } from "@/features/notices"
import { RoutineEditor } from "@/features/routine"
import {
  SectionPanel,
  SectionPicker,
  SectionStudents,
} from "@/features/sections"
import { StudentList } from "@/features/students"
import { SubjectPanel } from "@/features/subjects"
import { TeacherList } from "@/features/teachers"
import type { SessionUser } from "@/shared/api/session"
import { messages } from "@/shared/i18n/messages.bn"

const groups: PageGroup[] = [
  {
    pages: [
      {
        path: "/dashboard",
        label: messages.tabs.dashboard,
        icon: LayoutDashboard,
        content: <DashboardPanel />,
      },
      {
        path: "/notices",
        label: messages.tabs.notices,
        icon: Megaphone,
        content: <NoticeBoard canEdit />,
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
        content: (
          <>
            <CreateClassForm />
            <ClassGrid />
          </>
        ),
      },
      {
        path: "/sections",
        label: messages.tabs.sections,
        icon: LayoutGrid,
        content: (
          <ClassPicker>
            {(classId) => (
              <Fragment key={classId}>
                <div className="grid items-start gap-6 lg:grid-cols-2">
                  <SectionPanel classId={classId} />
                  <SubjectPanel classId={classId} />
                </div>
                <SectionStudents classId={classId} />
              </Fragment>
            )}
          </ClassPicker>
        ),
      },
      {
        path: "/students",
        label: messages.tabs.students,
        icon: Users,
        content: <StudentList canEdit />,
      },
      {
        path: "/teachers",
        label: messages.tabs.teachers,
        icon: UserRound,
        content: (
          <>
            <CreateTeacherForm />
            <TeacherList />
          </>
        ),
      },
    ],
  },
  {
    label: messages.layout.groups.study,
    pages: [
      {
        path: "/routine",
        label: messages.tabs.routine,
        icon: CalendarDays,
        content: (
          <ClassPicker>
            {(classId) => (
              <SectionPicker key={classId} classId={classId}>
                {(sectionId) => (
                  <RoutineEditor
                    key={sectionId}
                    classId={classId}
                    sectionId={sectionId}
                  />
                )}
              </SectionPicker>
            )}
          </ClassPicker>
        ),
      },
      {
        path: "/attendance",
        label: messages.tabs.attendance,
        icon: ClipboardCheck,
        content: (
          <ClassPicker>
            {(classId) => (
              <SectionPicker key={classId} classId={classId}>
                {(sectionId) => (
                  <AttendanceSheet key={sectionId} sectionId={sectionId} />
                )}
              </SectionPicker>
            )}
          </ClassPicker>
        ),
      },
      {
        path: "/exams",
        label: messages.tabs.exams,
        icon: FileText,
        content: (
          <ClassPicker>
            {(classId) => <ClassExams key={classId} classId={classId} />}
          </ClassPicker>
        ),
      },
    ],
  },
  {
    label: messages.layout.groups.accounts,
    pages: [
      {
        path: "/fees",
        label: messages.tabs.fees,
        icon: Wallet,
        content: (
          <ClassPicker>
            {(classId) => (
              <Fragment key={classId}>
                <FeePanel classId={classId} />
                <FeePicker classId={classId}>
                  {(feeId) => <FeePayments key={feeId} feeId={feeId} />}
                </FeePicker>
              </Fragment>
            )}
          </ClassPicker>
        ),
      },
    ],
  },
]

export function AdminHome({ user }: { user: SessionUser }) {
  return <AppShell user={user} groups={groups} />
}
