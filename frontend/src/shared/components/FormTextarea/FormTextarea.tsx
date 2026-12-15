import { Label } from "@/components/ui/label"
import { Textarea } from "@/components/ui/textarea"

interface FormTextareaProps {
  id: string
  label: string
  value: string
  maxLength: number
  error?: string
  onValueChange: (value: string) => void
}

export function FormTextarea({
  id,
  label,
  value,
  maxLength,
  error,
  onValueChange,
}: FormTextareaProps) {
  const errorId = `${id}-error`

  return (
    <div className="flex flex-col gap-1.5">
      <Label htmlFor={id} className="text-xs font-medium">
        {label}
      </Label>
      <Textarea
        id={id}
        className="max-h-64 min-h-28"
        maxLength={maxLength}
        aria-invalid={Boolean(error)}
        aria-describedby={error ? errorId : undefined}
        value={value}
        onChange={(event) => onValueChange(event.target.value)}
      />
      {error ? (
        <p id={errorId} className="text-xs text-destructive" role="alert">
          {error}
        </p>
      ) : null}
    </div>
  )
}
