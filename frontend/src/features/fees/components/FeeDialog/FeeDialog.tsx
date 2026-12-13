import { useState } from "react"

import { useCreateFee } from "@/features/fees/hooks/useCreateFee"
import { parseAmount } from "@/features/fees/model/amount"
import { EditDialog } from "@/shared/components/EditDialog"
import { FormField } from "@/shared/components/FormField"
import { messages } from "@/shared/i18n/messages.bn"
import { getNameError } from "@/shared/lib/profileValidation"

interface FeeDialogProps {
  classId: string
  onClose: () => void
}

export function FeeDialog({ classId, onClose }: FeeDialogProps) {
  const [title, setTitle] = useState("")
  const [amountText, setAmountText] = useState("")
  const [dueOn, setDueOn] = useState("")
  const [isSubmitted, setIsSubmitted] = useState(false)
  const mutation = useCreateFee(classId)

  const amount = parseAmount(amountText)
  const titleError = getNameError(title)

  const handleSubmit = () => {
    setIsSubmitted(true)
    if (!titleError && amount !== null && dueOn) {
      mutation.mutate(
        { title: title.trim(), amount, dueOn },
        { onSuccess: onClose }
      )
    }
  }

  return (
    <EditDialog
      title={messages.fees.add}
      description={messages.fees.hint}
      isSaving={mutation.isPending}
      error={mutation.error}
      onSubmit={handleSubmit}
      onClose={onClose}
    >
      <FormField
        id="fee-title"
        label={messages.fees.title}
        placeholder={messages.fees.titlePlaceholder}
        value={title}
        maxLength={100}
        error={isSubmitted ? titleError : undefined}
        onValueChange={setTitle}
      />
      <FormField
        id="fee-amount"
        inputMode="decimal"
        label={messages.fees.amount}
        placeholder={messages.fees.amountPlaceholder}
        value={amountText}
        error={
          isSubmitted && amount === null
            ? messages.fees.amountInvalid
            : undefined
        }
        onValueChange={setAmountText}
      />
      <FormField
        id="fee-due-on"
        type="date"
        label={messages.fees.dueOn}
        value={dueOn}
        error={isSubmitted && !dueOn ? messages.fees.dateRequired : undefined}
        onValueChange={setDueOn}
      />
    </EditDialog>
  )
}
