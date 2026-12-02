import { Pencil, Trash2 } from "lucide-react"

import { Button } from "@/components/ui/button"
import { messages } from "@/shared/i18n/messages.bn"

interface RowActionsProps {
  /** Name of the row, read out with each button. */
  name: string
  isDeleting: boolean
  onEdit: () => void
  onDelete: () => void
}

export function RowActions({
  name,
  isDeleting,
  onEdit,
  onDelete,
}: RowActionsProps) {
  return (
    <div className="flex justify-end gap-2">
      <Button
        type="button"
        variant="outline"
        size="icon-sm"
        aria-label={`${messages.profile.edit}: ${name}`}
        onClick={onEdit}
      >
        <Pencil aria-hidden="true" />
      </Button>
      <Button
        type="button"
        variant="outline"
        size="icon-sm"
        disabled={isDeleting}
        aria-label={`${messages.list.delete}: ${name}`}
        onClick={onDelete}
      >
        <Trash2 aria-hidden="true" />
      </Button>
    </div>
  )
}
