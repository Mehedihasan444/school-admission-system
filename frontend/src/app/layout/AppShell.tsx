import { useEffect } from "react"
import { Navigate, Route, Routes, useLocation } from "react-router"

import { AppFooter } from "@/app/layout/AppFooter"
import { Brand } from "@/app/layout/Brand"
import { MobileNav } from "@/app/layout/MobileNav"
import type { PageGroup } from "@/app/layout/pages"
import { SideNav } from "@/app/layout/SideNav"
import { UserMenu } from "@/features/auth"
import type { SessionUser } from "@/shared/api/session"
import { messages } from "@/shared/i18n/messages.bn"

interface AppShellProps {
  user: SessionUser
  groups: PageGroup[]
}

export function AppShell({ user, groups }: AppShellProps) {
  const { pathname } = useLocation()
  const pages = groups.flatMap((group) => group.pages)
  const current = pages.find(({ path }) => path === pathname) ?? pages[0]

  useEffect(() => {
    window.scrollTo(0, 0)
  }, [pathname])

  return (
    <div className="lg:pl-60">
      <title>{`${current.label} | ${messages.appTitle}`}</title>

      <aside className="fixed inset-y-0 left-0 hidden w-60 flex-col bg-sidebar lg:flex">
        <div className="flex h-16 shrink-0 items-center border-b border-sidebar-border px-6">
          <Brand />
        </div>
        <SideNav groups={groups} />
      </aside>

      <div className="flex min-h-svh min-w-0 flex-col">
        <header className="sticky top-0 z-20 flex h-16 shrink-0 items-center gap-2 border-b bg-card px-4 sm:px-6 lg:px-8">
          <MobileNav groups={groups} />
          <h1 className="min-w-0 flex-1 truncate text-lg font-bold sm:text-xl">
            {current.label}
          </h1>
          <UserMenu user={user} />
        </header>

        <main className="flex-1 px-4 py-6 sm:px-6 lg:px-8">
          <div className="mx-auto flex max-w-6xl flex-wrap items-start gap-x-4 gap-y-6 *:w-full *:min-w-0">
            <Routes>
              {pages.map(({ path, content }) => (
                <Route key={path} path={path} element={content} />
              ))}
              <Route
                path="*"
                element={<Navigate to={pages[0].path} replace />}
              />
            </Routes>
          </div>
        </main>

        <AppFooter />
      </div>
    </div>
  )
}
