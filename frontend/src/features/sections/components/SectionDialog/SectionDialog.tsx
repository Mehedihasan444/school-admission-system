import { useState } from "react"

import { useSaveSection } from "@/features/sections/hooks/useSaveSection"
import type { Section } from "@/features/sections/model/types"
import { EditDialog } from "@/shared/components/EditDialog"
import { FormField } from "@/shared/components/FormField"
import { messages } from "@/shared/i18n/messages.bn"
import { getNameError } from "@/shared/lib/profileValidation"

interface SectionDialogProps {
  classId: string
  /** Leave out to create a new section. */
  section?: Section
  onClose: () => void
}

export function SectionDialog({
  classId,
  section,
  onClose,
}: SectionDialogProps) {
  const [name, setName] = useState(section?.name ?? "")
  const [isSubmitted, setIsSubmitted] = useState(false)
  const mutation = useSaveSection(classId, section?.id)
  const nameError = getNameError(name)

  const handleSubmit = () => {
    setIsSubmitted(true)
    if (!nameError) {
      mutation.mutate(name.trim(), { onSuccess: onClose })
    }
  }

  return (
    <EditDialog
      title={section ? messages.sections.rename : messages.sections.add}
      description={messages.sections.nameHint}
      isSaving={mutation.isPending}
      error={mutation.error}
      onSubmit={handleSubmit}
      onClose={onClose}
    >
      <FormField
        id="section-name"
        label={messages.sections.name}
        value={name}
        maxLength={50}
        error={isSubmitted ? nameError : undefined}
        onValueChange={setName}
      />
    </EditDialog>
  )
}
