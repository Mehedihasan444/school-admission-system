import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { fireEvent, render, screen, waitFor } from "@testing-library/react"
import { beforeEach, describe, expect, it, vi } from "vitest"

import * as noticesApi from "@/features/notices/api/noticesApi"
import { NoticeBoard } from "@/features/notices/components/NoticeBoard"
import type { Notice } from "@/features/notices/model/types"
import { messages } from "@/shared/i18n/messages.bn"

const notice: Notice = {
  id: "n-1",
  title: "Holiday",
  body: "School is closed.",
  audience: "EVERYONE",
  postedBy: "Admin",
  postedAt: "2026-12-22T04:00:00Z",
}

function renderBoard(canEdit: boolean) {
  render(
    <QueryClientProvider client={new QueryClient()}>
      <NoticeBoard canEdit={canEdit} />
    </QueryClientProvider>
  )
}

describe("NoticeBoard", () => {
  beforeEach(() => {
    vi.spyOn(noticesApi, "listNotices").mockResolvedValue([notice])
  })

  it("is read-only for teachers and students", async () => {
    renderBoard(false)

    expect(await screen.findByText(notice.body)).toBeInTheDocument()
    expect(screen.queryByRole("button")).not.toBeInTheDocument()
  })

  it("lets an admin post a complete notice", async () => {
    const post = vi.spyOn(noticesApi, "postNotice").mockResolvedValue(notice)
    renderBoard(true)

    fireEvent.click(screen.getByText(messages.notices.add))
    fireEvent.change(screen.getByLabelText(messages.notices.title), {
      target: { value: "Exam" },
    })
    fireEvent.click(screen.getByText(messages.profile.save))
    expect(screen.getByText(messages.notices.bodyRequired)).toBeInTheDocument()
    expect(post).not.toHaveBeenCalled()

    fireEvent.change(screen.getByLabelText(messages.notices.body), {
      target: { value: "Starts Sunday." },
    })
    fireEvent.click(screen.getByText(messages.profile.save))
    await waitFor(() =>
      expect(post.mock.calls[0]?.[0]).toEqual({
        title: "Exam",
        body: "Starts Sunday.",
        audience: "EVERYONE",
      })
    )
  })
})
