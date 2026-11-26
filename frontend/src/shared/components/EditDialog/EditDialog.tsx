import type { FormEvent, ReactNode } from "react"

import { Button } from "@/components/ui/button"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog"
import { InlineError } from "@/shared/components/InlineError"
import { messages } from "@/shared/i18n/messages.bn"

interface EditDialogProps {
  title: string
  description: string
  isSaving: boolean
  error: unknown
  onSubmit: () => void
  onClose: () => void
  children: ReactNode
}

export function EditDialog({
  title,
  description,
  isSaving,
  error,
  onSubmit,
  onClose,
  children,
}: EditDialogProps) {
  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    onSubmit()
  }

  return (
    <Dialog open onOpenChange={(isOpen) => (isOpen ? undefined : onClose())}>
      <DialogContent className="max-h-[calc(100svh-2rem)] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
          <DialogDescription>{description}</DialogDescription>
        </DialogHeader>
        <form
          onSubmit={handleSubmit}
          className="flex flex-col gap-4"
          noValidate
        >
          {children}
          {error ? <InlineError error={error} /> : null}
          <DialogFooter>
            <Button type="button" variant="outline" onClick={onClose}>
              {messages.profile.cancel}
            </Button>
            <Button type="submit" disabled={isSaving}>
              {isSaving ? messages.profile.saving : messages.profile.save}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
