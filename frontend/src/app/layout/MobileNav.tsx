import { useState } from "react"
import { Menu } from "lucide-react"

import { Brand } from "@/app/layout/Brand"
import type { PageGroup } from "@/app/layout/pages"
import { SideNav } from "@/app/layout/SideNav"
import { Button } from "@/components/ui/button"
import {
  Sheet,
  SheetContent,
  SheetTitle,
  SheetTrigger,
} from "@/components/ui/sheet"
import { messages } from "@/shared/i18n/messages.bn"

interface MobileNavProps {
  groups: PageGroup[]
}

export function MobileNav({ groups }: MobileNavProps) {
  const [isOpen, setIsOpen] = useState(false)

  return (
    <Sheet open={isOpen} onOpenChange={setIsOpen}>
      <SheetTrigger
        render={
          <Button
            variant="ghost"
            className="-ml-2 size-11 lg:hidden"
            aria-label={messages.layout.openMenu}
          />
        }
      >
        <Menu className="size-5" aria-hidden="true" />
      </SheetTrigger>
      <SheetContent
        side="left"
        className="gap-0 border-sidebar-border bg-sidebar text-sidebar-foreground"
      >
        <SheetTitle className="flex h-16 items-center border-b border-sidebar-border px-6">
          <Brand />
        </SheetTitle>
        <SideNav groups={groups} onNavigate={() => setIsOpen(false)} />
      </SheetContent>
    </Sheet>
  )
}
