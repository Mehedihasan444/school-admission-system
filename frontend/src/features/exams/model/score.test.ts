import { describe, expect, it } from "vitest"

import { parseScore } from "@/features/exams/model/score"

describe("parseScore", () => {
  it.each([
    ["0", 0],
    ["100", 100],
    [" ৭২.৫ ", 72.5],
  ])("reads %s", (text, score) => {
    expect(parseScore(text, 100)).toBe(score)
  })

  it.each(["", "-1", "100.5", "50.123", "abc", "1e2"])("rejects %s", (text) => {
    expect(parseScore(text, 100)).toBeNull()
  })
})
