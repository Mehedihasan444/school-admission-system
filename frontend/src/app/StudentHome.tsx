import { AdmissionPage } from "@/app/AdmissionPage"
import { HomeTabs } from "@/app/HomeTabs"
import { MyAttendance } from "@/features/attendance"
import { MyResults } from "@/features/exams"
import { MyFees } from "@/features/fees"
import { useMyHolds } from "@/features/holds"
import { NoticeBoard } from "@/features/notices"
import { MyRoutine } from "@/features/routine"
import { messages } from "@/shared/i18n/messages.bn"

export function StudentHome() {
  const { data: holds = [] } = useMyHolds()
  const isAdmitted = holds.some(({ status }) => status === "CONFIRMED")

  const admission = {
    id: "admission",
    label: messages.tabs.admission,
    content: <AdmissionPage />,
  }
  const notices = {
    id: "notices",
    label: messages.tabs.notices,
    content: <NoticeBoard />,
  }
  const studentTabs = [
    {
      id: "routine",
      label: messages.tabs.routine,
      content: <MyRoutine viewer="student" />,
    },
    {
      id: "attendance",
      label: messages.tabs.attendance,
      content: <MyAttendance />,
    },
    {
      id: "results",
      label: messages.tabs.results,
      content: <MyResults />,
    },
    {
      id: "fees",
      label: messages.tabs.fees,
      content: <MyFees />,
    },
  ]

  return (
    <HomeTabs
      tabs={
        isAdmitted ? [admission, notices, ...studentTabs] : [admission, notices]
      }
    />
  )
}
