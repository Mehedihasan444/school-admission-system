import type { ReactNode } from "react"

import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs"

interface HomeTabsProps {
  tabs: { id: string; label: string; content: ReactNode }[]
}

export function HomeTabs({ tabs }: HomeTabsProps) {
  return (
    <Tabs defaultValue={tabs[0]?.id}>
      {tabs.length > 1 ? (
        <div className="overflow-x-auto">
          <TabsList className="w-max min-w-full sm:min-w-fit">
            {tabs.map(({ id, label }) => (
              <TabsTrigger key={id} value={id} className="px-3">
                {label}
              </TabsTrigger>
            ))}
          </TabsList>
        </div>
      ) : null}
      {tabs.map(({ id, content }) => (
        <TabsContent key={id} value={id} className="mt-4 flex flex-col gap-6">
          {content}
        </TabsContent>
      ))}
    </Tabs>
  )
}
