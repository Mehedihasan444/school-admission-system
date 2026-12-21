import { CalendarDays, ClipboardCheck, Megaphone, Wallet } from "lucide-react"
import { Link } from "react-router"

import { buttonVariants } from "@/components/ui/button"
import { SeatOverview } from "@/features/classes"
import { DashboardPanel } from "@/features/dashboard"
import { RecentNotices } from "@/features/notices"
import { cn } from "@/lib/utils"
import { messages } from "@/shared/i18n/messages.bn"

const { actions } = messages.dashboard

const QUICK_ACTIONS = [
  { to: "/attendance", label: actions.attendance, icon: ClipboardCheck },
  { to: "/fees", label: actions.fees, icon: Wallet },
  { to: "/routine", label: actions.routine, icon: CalendarDays },
  { to: "/notices", label: actions.notices, icon: Megaphone },
]

function SeeAllLink({ to, label }: { to: string; label: string }) {
  return (
    <Link
      to={to}
      aria-label={`${messages.dashboard.seeAll}: ${label}`}
      className={buttonVariants({ variant: "link", size: "sm" })}
    >
      {messages.dashboard.seeAll}
    </Link>
  )
}

export function DashboardPage() {
  return (
    <>
      <DashboardPanel />

      <nav
        aria-label={messages.dashboard.quickActions}
        className="grid grid-cols-2 gap-3 lg:grid-cols-4"
      >
        {QUICK_ACTIONS.map(({ to, label, icon: Icon }) => (
          <Link
            key={to}
            to={to}
            className={cn(
              buttonVariants({ variant: "outline" }),
              "h-11 justify-start bg-card px-4"
            )}
          >
            <Icon className="text-primary" aria-hidden="true" />
            {label}
          </Link>
        ))}
      </nav>

      <div className="grid items-start gap-6 lg:grid-cols-[3fr_2fr]">
        <SeatOverview>
          <SeeAllLink to="/classes" label={messages.tabs.classes} />
        </SeatOverview>
        <RecentNotices>
          <SeeAllLink to="/notices" label={messages.tabs.notices} />
        </RecentNotices>
      </div>
    </>
  )
}
