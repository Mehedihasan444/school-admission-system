import {
  Award,
  CalendarDays,
  ClipboardCheck,
  Megaphone,
  School,
  Wallet,
} from "lucide-react"
import { AdmissionPage } from "@/app/AdmissionPage"
import { AppShell } from "@/app/layout/AppShell"
import { LoadingScreen } from "@/app/layout/LoadingScreen"
import type { PageGroup } from "@/app/layout/pages"
import { MyAttendance } from "@/features/attendance"
import { MyResults } from "@/features/exams"
import { MyFees } from "@/features/fees"
import { useMyHolds } from "@/features/holds"
import { NoticeBoard } from "@/features/notices"
import { MyRoutine } from "@/features/routine"
import type { SessionUser } from "@/shared/api/session"
import { messages } from "@/shared/i18n/messages.bn"

const applicantGroups: PageGroup[] = [
  {
    pages: [
      {
        path: "/admission",
        label: messages.tabs.admission,
        icon: School,
        content: <AdmissionPage />,
      },
      {
        path: "/notices",
        label: messages.tabs.notices,
        icon: Megaphone,
        content: <NoticeBoard />,
      },
    ],
  },
]

const admittedGroups: PageGroup[] = [
  ...applicantGroups,
  {
    label: messages.layout.groups.study,
    pages: [
      {
        path: "/routine",
        label: messages.tabs.routine,
        icon: CalendarDays,
        content: <MyRoutine viewer="student" />,
      },
      {
        path: "/attendance",
        label: messages.tabs.attendance,
        icon: ClipboardCheck,
        content: <MyAttendance />,
      },
      {
        path: "/results",
        label: messages.tabs.results,
        icon: Award,
        content: <MyResults />,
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
        content: <MyFees />,
      },
    ],
  },
]

export function StudentHome({ user }: { user: SessionUser }) {
  const { data: holds = [], isPending } = useMyHolds()

  // The menu depends on the applications, so a reloaded page has to wait for them.
  if (isPending) {
    return <LoadingScreen />
  }

  const isAdmitted = holds.some(({ status }) => status === "CONFIRMED")
  return (
    <AppShell
      user={user}
      groups={isAdmitted ? admittedGroups : applicantGroups}
    />
  )
}
