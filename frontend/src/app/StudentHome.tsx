import { useState } from "react"

import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs"
import { ClassGrid } from "@/features/classes"
import { MyHoldsPanel, useApplyHold, useMyHolds } from "@/features/holds"
import { MyRoutine } from "@/features/routine"
import { MyStudentProfile } from "@/features/students"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

export function StudentHome() {
  const applyMutation = useApplyHold()
  const myHoldsQuery = useMyHolds()
  const [activeTab, setActiveTab] = useState("classes")

  const activeHoldCount =
    myHoldsQuery.data?.filter(
      (h) => h.status === "HELD" || h.status === "CONFIRMED"
    ).length ?? 0

  const applyingClassId = applyMutation.isPending
    ? applyMutation.variables
    : null

  return (
    <>
      {applyMutation.error ? <InlineError error={applyMutation.error} /> : null}

      {/* Mobile: Tabs */}
      <div className="lg:hidden">
        <Tabs value={activeTab} onValueChange={setActiveTab}>
          <TabsList className="grid w-full grid-cols-2">
            <TabsTrigger value="classes" className="w-full">
              {messages.classes.heading}
            </TabsTrigger>
            <TabsTrigger value="holds" className="relative w-full">
              {messages.holds.heading}
              {activeHoldCount > 0 && (
                <span className="ml-1.5 flex size-2 rounded-full bg-amber-500" />
              )}
            </TabsTrigger>
          </TabsList>
          <TabsContent value="classes" className="mt-5">
            <ClassGrid
              applyingClassId={applyingClassId}
              onApply={applyMutation.mutate}
              allHolds={myHoldsQuery.data ?? []}
            />
          </TabsContent>
          <TabsContent value="holds" className="mt-5 flex flex-col gap-6">
            <MyHoldsPanel />
            <MyRoutine viewer="student" />
            <MyStudentProfile />
          </TabsContent>
        </Tabs>
      </div>

      {/* Desktop: Class Grid + Sticky Applications Sidebar */}
      <div className="hidden gap-8 lg:flex lg:flex-row lg:items-start">
        <div className="flex min-w-0 flex-1 flex-col gap-6">
          <MyRoutine viewer="student" />
          <ClassGrid
            applyingClassId={applyingClassId}
            onApply={applyMutation.mutate}
            allHolds={myHoldsQuery.data ?? []}
          />
        </div>
        <div className="flex shrink-0 flex-col gap-6 lg:sticky lg:top-6 lg:w-[380px] xl:w-[400px]">
          <MyHoldsPanel />
          <MyStudentProfile />
        </div>
      </div>
    </>
  )
}
