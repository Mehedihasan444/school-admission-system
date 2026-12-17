import { NavLink } from "react-router"

import type { PageGroup } from "@/app/layout/pages"
import { cn } from "@/lib/utils"
import { messages } from "@/shared/i18n/messages.bn"

interface SideNavProps {
  groups: PageGroup[]
  onNavigate?: () => void
}

export function SideNav({ groups, onNavigate }: SideNavProps) {
  return (
    <nav
      aria-label={messages.layout.navigation}
      className="flex flex-col gap-6 overflow-y-auto px-3 py-4"
    >
      {groups.map(({ label, pages }) => (
        <div key={pages[0]?.path} className="flex flex-col gap-1">
          {label ? (
            <h2 className="px-3 pb-1 text-xs text-sidebar-foreground/65">
              {label}
            </h2>
          ) : null}
          <ul className="flex flex-col gap-0.5">
            {pages.map(({ path, label: pageLabel, icon: Icon }) => (
              <li key={path}>
                <NavLink
                  to={path}
                  onClick={onNavigate}
                  className={({ isActive }) =>
                    cn(
                      "flex min-h-11 items-center gap-3 rounded-md px-3 text-sm outline-none focus-visible:ring-2 focus-visible:ring-sidebar-ring lg:min-h-10",
                      isActive
                        ? "bg-sidebar-accent font-semibold text-sidebar-accent-foreground [&_svg]:text-sidebar-primary"
                        : "text-sidebar-foreground/85 hover:bg-sidebar-accent/50 hover:text-sidebar-foreground"
                    )
                  }
                >
                  <Icon className="size-4.5 shrink-0" aria-hidden="true" />
                  {pageLabel}
                </NavLink>
              </li>
            ))}
          </ul>
        </div>
      ))}
    </nav>
  )
}
