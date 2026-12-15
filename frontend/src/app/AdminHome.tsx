import { Fragment } from "react"

import { ClassExams } from "@/app/ClassExams"
import { HomeTabs } from "@/app/HomeTabs"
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
import { messages } from "@/shared/i18n/messages.bn"

export function AdminHome() {
  return (
    <HomeTabs
      tabs={[
        {
          id: "dashboard",
          label: messages.tabs.dashboard,
          content: <DashboardPanel />,
        },
        {
          id: "notices",
          label: messages.tabs.notices,
          content: <NoticeBoard canEdit />,
        },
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
        {
          id: "sections",
          label: messages.tabs.sections,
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
          id: "routine",
          label: messages.tabs.routine,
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
          id: "attendance",
          label: messages.tabs.attendance,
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
          id: "exams",
          label: messages.tabs.exams,
          content: (
            <ClassPicker>
              {(classId) => <ClassExams key={classId} classId={classId} />}
            </ClassPicker>
          ),
        },
        {
          id: "fees",
          label: messages.tabs.fees,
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
      ]}
    />
  )
}
