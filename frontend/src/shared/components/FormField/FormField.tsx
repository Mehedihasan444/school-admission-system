import type { ComponentProps } from "react"

import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"
import { cn } from "@/lib/utils"

interface FormFieldProps extends Omit<
  ComponentProps<typeof Input>,
  "onChange"
> {
  id: string
  label: string
  error?: string
  hint?: string
  onValueChange: (value: string) => void
}

export function FormField({
  id,
  label,
  error,
  hint,
  className,
  onValueChange,
  ...inputProps
}: FormFieldProps) {
  const noteId = `${id}-note`

  return (
    <div className="flex flex-col gap-1.5">
      <Label htmlFor={id} className="text-xs font-medium">
        {label}
      </Label>
      <Input
        id={id}
        aria-invalid={Boolean(error)}
        aria-describedby={error || hint ? noteId : undefined}
        className={cn("h-9 bg-card", className)}
        onChange={(event) => onValueChange(event.target.value)}
        {...inputProps}
      />
      {error ? (
        <p id={noteId} className="text-xs text-destructive" role="alert">
          {error}
        </p>
      ) : hint ? (
        <p id={noteId} className="text-xs text-muted-foreground">
          {hint}
        </p>
      ) : null}
    </div>
  )
}
