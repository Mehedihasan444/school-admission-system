import { useMyStudentProfile } from "@/features/students/hooks/useMyStudentProfile"
import { formatClasses } from "@/features/students/model/formatClasses"
import { InlineError } from "@/shared/components/InlineError"
import { ProfileCard } from "@/shared/components/ProfileCard"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn } from "@/shared/lib/format"

/** Shows nothing until the student has a confirmed admission. */
export function MyStudentProfile() {
  const { data: student, error } = useMyStudentProfile()

  if (error) {
    return <InlineError error={error} />
  }
  if (!student) {
    return null
  }

  return (
    <ProfileCard
      heading={messages.profile.heading}
      rows={[
        { label: messages.profile.fullName, value: student.fullName },
        { label: messages.students.studentId, value: student.studentId },
        {
          label: messages.students.classes,
          value: formatClasses(student.classes),
        },
        {
          label: messages.students.admittedAt,
          value: formatDateBn(student.admittedAt),
        },
        {
          label: messages.students.dateOfBirth,
          value: student.dateOfBirth && formatDateBn(student.dateOfBirth),
        },
        { label: messages.students.guardianName, value: student.guardianName },
        {
          label: messages.students.guardianPhone,
          value: student.guardianPhone,
        },
        { label: messages.students.address, value: student.address },
      ]}
    />
  )
}
