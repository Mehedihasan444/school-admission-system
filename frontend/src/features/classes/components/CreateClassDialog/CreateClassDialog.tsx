import { useState } from "react"

import { useCreateClass } from "@/features/classes/hooks/useCreateClass"
import { EditDialog } from "@/shared/components/EditDialog"
import { FormField } from "@/shared/components/FormField"
import { messages } from "@/shared/i18n/messages.bn"
import { normalizeBanglaDigits } from "@/shared/lib/format"

const MIN_SEATS = 1
const MAX_SEATS = 100_000

/** Returns null when the text is not an allowed number of seats. */
function parseSeats(text: string): number | null {
  const normalized = normalizeBanglaDigits(text.trim())
  const seats = Number(normalized)
  return /^\d+$/.test(normalized) && seats >= MIN_SEATS && seats <= MAX_SEATS
    ? seats
    : null
}

interface CreateClassDialogProps {
  onClose: () => void
}

export function CreateClassDialog({ onClose }: CreateClassDialogProps) {
  const [name, setName] = useState("")
  const [seats, setSeats] = useState("")
  const [isSubmitted, setIsSubmitted] = useState(false)
  const mutation = useCreateClass()
  const totalSeats = parseSeats(seats)

  const handleSubmit = () => {
    setIsSubmitted(true)
    if (name.trim() && totalSeats !== null) {
      mutation.mutate({ name: name.trim(), totalSeats }, { onSuccess: onClose })
    }
  }

  return (
    <EditDialog
      title={messages.createClass.heading}
      description={messages.createClass.description}
      isSaving={mutation.isPending}
      error={mutation.error}
      onSubmit={handleSubmit}
      onClose={onClose}
    >
      <FormField
        id="class-name"
        label={messages.createClass.nameLabel}
        placeholder={messages.createClass.namePlaceholder}
        value={name}
        error={
          isSubmitted && !name.trim()
            ? messages.createClass.nameRequired
            : undefined
        }
        onValueChange={setName}
      />
      <FormField
        id="class-seats"
        inputMode="numeric"
        label={messages.createClass.seatsLabel}
        placeholder={messages.createClass.seatsPlaceholder}
        value={seats}
        error={
          isSubmitted && totalSeats === null
            ? messages.createClass.seatsInvalid
            : undefined
        }
        onValueChange={setSeats}
      />
    </EditDialog>
  )
}
