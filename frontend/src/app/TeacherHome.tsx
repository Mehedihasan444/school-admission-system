import { HomeTabs } from "@/app/HomeTabs"
import { AttendanceSheet } from "@/features/attendance"
import { ClassGrid } from "@/features/classes"
import { ExamPicker, MarksSheet } from "@/features/exams"
import { NoticeBoard } from "@/features/notices"
import { MyRoutine } from "@/features/routine"
import { MySectionPicker } from "@/features/sections"
import { StudentList } from "@/features/students"
import { MySubjectPicker } from "@/features/subjects"
import { MyTeacherProfile } from "@/features/teachers"
import { messages } from "@/shared/i18n/messages.bn"

export function TeacherHome() {
  return (
    <HomeTabs
      tabs={[
        {
          id: "notices",
          label: messages.tabs.notices,
          content: <NoticeBoard />,
        },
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
          id: "attendance",
          label: messages.tabs.attendance,
          content: (
            <MySectionPicker>
              {(sectionId) => (
                <AttendanceSheet key={sectionId} sectionId={sectionId} />
              )}
            </MySectionPicker>
          ),
        },
        {
          id: "exams",
          label: messages.tabs.exams,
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
        {
          id: "profile",
          label: messages.tabs.profile,
          content: <MyTeacherProfile />,
        },
      ]}
    />
  )
}
