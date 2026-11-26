import type { ReactNode } from "react"

import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs"

interface HomeTabsProps {
  tabs: { id: string; label: string; content: ReactNode }[]
}

export function HomeTabs({ tabs }: HomeTabsProps) {
  return (
    <Tabs defaultValue={tabs[0]?.id}>
      <TabsList className="w-full sm:w-fit">
        {tabs.map(({ id, label }) => (
          <TabsTrigger key={id} value={id} className="sm:px-4">
            {label}
          </TabsTrigger>
        ))}
      </TabsList>
      {tabs.map(({ id, content }) => (
        <TabsContent key={id} value={id} className="mt-4 flex flex-col gap-6">
          {content}
        </TabsContent>
      ))}
    </Tabs>
  )
}
