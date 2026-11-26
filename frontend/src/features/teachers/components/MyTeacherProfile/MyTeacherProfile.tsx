import { useMyTeacherProfile } from "@/features/teachers/hooks/useMyTeacherProfile"
import { InlineError } from "@/shared/components/InlineError"
import { ProfileCard } from "@/shared/components/ProfileCard"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn } from "@/shared/lib/format"

export function MyTeacherProfile() {
  const { data: teacher, error } = useMyTeacherProfile()

  if (error) {
    return <InlineError error={error} />
  }
  if (!teacher) {
    return null
  }

  return (
    <ProfileCard
      heading={messages.profile.heading}
      rows={[
        { label: messages.profile.fullName, value: teacher.fullName },
        { label: messages.profile.email, value: teacher.email },
        { label: messages.teachers.subject, value: teacher.subject },
        { label: messages.teachers.phone, value: teacher.phone },
        {
          label: messages.teachers.joinedOn,
          value: teacher.joinedOn && formatDateBn(teacher.joinedOn),
        },
      ]}
    />
  )
}
