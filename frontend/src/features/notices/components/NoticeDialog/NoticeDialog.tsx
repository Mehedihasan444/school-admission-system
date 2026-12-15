import { useState } from "react"

import { usePostNotice } from "@/features/notices/hooks/usePostNotice"
import type { NoticeAudience } from "@/features/notices/model/types"
import { EditDialog } from "@/shared/components/EditDialog"
import { FormField } from "@/shared/components/FormField"
import { FormSelect } from "@/shared/components/FormSelect"
import { FormTextarea } from "@/shared/components/FormTextarea"
import { messages } from "@/shared/i18n/messages.bn"

const { audiences } = messages.notices
const AUDIENCE_OPTIONS = (Object.keys(audiences) as NoticeAudience[]).map(
  (value) => ({ value, label: audiences[value] })
)

interface NoticeDialogProps {
  onClose: () => void
}

export function NoticeDialog({ onClose }: NoticeDialogProps) {
  const [title, setTitle] = useState("")
  const [body, setBody] = useState("")
  const [audience, setAudience] = useState<NoticeAudience>("EVERYONE")
  const [isSubmitted, setIsSubmitted] = useState(false)
  const mutation = usePostNotice()

  const input = { title: title.trim(), body: body.trim(), audience }

  const handleSubmit = () => {
    setIsSubmitted(true)
    if (input.title && input.body) {
      mutation.mutate(input, { onSuccess: onClose })
    }
  }

  return (
    <EditDialog
      title={messages.notices.add}
      description={messages.notices.hint}
      isSaving={mutation.isPending}
      error={mutation.error}
      onSubmit={handleSubmit}
      onClose={onClose}
    >
      <FormField
        id="notice-title"
        label={messages.notices.title}
        value={title}
        maxLength={150}
        error={
          isSubmitted && !input.title
            ? messages.notices.titleRequired
            : undefined
        }
        onValueChange={setTitle}
      />
      <FormTextarea
        id="notice-body"
        label={messages.notices.body}
        value={body}
        maxLength={4000}
        error={
          isSubmitted && !input.body ? messages.notices.bodyRequired : undefined
        }
        onValueChange={setBody}
      />
      <FormSelect
        id="notice-audience"
        label={messages.notices.audience}
        value={audience}
        options={AUDIENCE_OPTIONS}
        onValueChange={(value) => setAudience(value as NoticeAudience)}
      />
    </EditDialog>
  )
}
