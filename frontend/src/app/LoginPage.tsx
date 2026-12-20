import { AppFooter } from "@/app/layout/AppFooter"
import { Brand } from "@/app/layout/Brand"
import { AuthPage } from "@/features/auth"
import { messages } from "@/shared/i18n/messages.bn"
import { formatWeekDateBn } from "@/shared/lib/format"
import { getSchoolToday } from "@/shared/lib/schoolCalendar"

export function LoginPage() {
  return (
    <div className="flex min-h-svh flex-col">
      <div className="grid flex-1 grid-rows-[auto_1fr] lg:grid-cols-[5fr_6fr] lg:grid-rows-1">
        <aside className="flex flex-col gap-6 bg-sidebar px-4 py-5 text-sidebar-foreground sm:px-6 lg:gap-10 lg:px-12 lg:py-10">
          <div className="flex flex-wrap items-center justify-between gap-x-6 gap-y-2">
            <Brand />
            <p className="text-xs text-sidebar-foreground/80 sm:text-sm">
              {formatWeekDateBn(getSchoolToday())}
            </p>
          </div>

          <div className="hidden max-w-lg flex-1 flex-col justify-center gap-10 lg:flex">
            <h1 className="text-4xl leading-snug font-bold text-balance">
              {messages.welcome.heading}
            </h1>
            <dl className="flex flex-col divide-y divide-sidebar-border border-y border-sidebar-border">
              {messages.welcome.roles.map(({ name, work }) => (
                <div key={name} className="flex gap-4 py-3.5 text-sm">
                  <dt className="w-24 shrink-0 font-semibold text-sidebar-primary">
                    {name}
                  </dt>
                  <dd className="text-sidebar-foreground/90">{work}</dd>
                </div>
              ))}
            </dl>
          </div>
        </aside>

        <main className="flex items-start justify-center px-4 py-8 sm:px-6 sm:py-12 lg:items-center">
          <AuthPage />
        </main>
      </div>
      <AppFooter />
    </div>
  )
}
