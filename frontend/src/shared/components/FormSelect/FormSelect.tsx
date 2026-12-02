import { Label } from "@/components/ui/label"
import { NativeSelect, NativeSelectOption } from "@/components/ui/native-select"

interface FormSelectProps {
  id: string
  label: string
  value: string
  options: { value: string; label: string }[]
  /** Text of the empty choice. Leave out when a value is always set. */
  placeholder?: string
  error?: string
  onValueChange: (value: string) => void
}

export function FormSelect({
  id,
  label,
  value,
  options,
  placeholder,
  error,
  onValueChange,
}: FormSelectProps) {
  const errorId = `${id}-error`

  return (
    <div className="flex flex-col gap-1.5">
      <Label htmlFor={id} className="text-xs font-medium">
        {label}
      </Label>
      <NativeSelect
        id={id}
        className="w-full"
        aria-invalid={Boolean(error)}
        aria-describedby={error ? errorId : undefined}
        value={value}
        onChange={(event) => onValueChange(event.target.value)}
      >
        {placeholder ? (
          <NativeSelectOption value="">{placeholder}</NativeSelectOption>
        ) : null}
        {options.map((option) => (
          <NativeSelectOption key={option.value} value={option.value}>
            {option.label}
          </NativeSelectOption>
        ))}
      </NativeSelect>
      {error ? (
        <p id={errorId} className="text-xs text-destructive" role="alert">
          {error}
        </p>
      ) : null}
    </div>
  )
}
