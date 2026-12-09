import { CheckCircle2 } from "lucide-react"

interface SavedNoteProps {
  message: string
}

export function SavedNote({ message }: SavedNoteProps) {
  return (
    <div
      className="flex items-center gap-1.5 text-xs font-medium text-emerald-600"
      role="status"
    >
      <CheckCircle2 className="size-3.5" aria-hidden="true" />
      <span>{message}</span>
    </div>
  )
}
