import type { ReactNode } from "react"

import { useFees } from "@/features/fees/hooks/useFees"
import { SelectScope } from "@/shared/components/SelectScope"
import { messages } from "@/shared/i18n/messages.bn"

interface FeePickerProps {
  classId: string
  children: (feeId: string) => ReactNode
}

export function FeePicker({ classId, children }: FeePickerProps) {
  return (
    <SelectScope
      id="fee-picker"
      label={messages.fees.title}
      emptyMessage={messages.fees.noFees}
      query={useFees(classId)}
      getLabel={({ title }) => title}
    >
      {({ id }) => children(id)}
    </SelectScope>
  )
}
