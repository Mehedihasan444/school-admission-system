import { AdmissionPage } from "@/app/AdmissionPage"
import { HomeTabs } from "@/app/HomeTabs"
import { MyAttendance } from "@/features/attendance"
import { useMyHolds } from "@/features/holds"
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
  ]

  return (
    <HomeTabs tabs={isAdmitted ? [admission, ...studentTabs] : [admission]} />
  )
}
