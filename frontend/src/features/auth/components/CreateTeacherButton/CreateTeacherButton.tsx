import { useState } from "react"

import { Button } from "@/components/ui/button"
import { CreateTeacherDialog } from "@/features/auth/components/CreateTeacherDialog"
import { messages } from "@/shared/i18n/messages.bn"

export function CreateTeacherButton() {
  const [isOpen, setIsOpen] = useState(false)

  return (
    <>
      <Button type="button" className="px-3" onClick={() => setIsOpen(true)}>
        {messages.createTeacher.open}
      </Button>
      {isOpen ? <CreateTeacherDialog onClose={() => setIsOpen(false)} /> : null}
    </>
  )
}
