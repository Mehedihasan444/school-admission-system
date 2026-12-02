import type { EnrolledClass } from "@/features/students/model/types"

export function formatClasses(classes: EnrolledClass[]): string {
  return classes
    .map(({ name, section }) => (section ? `${name} (${section})` : name))
    .join(", ")
}
