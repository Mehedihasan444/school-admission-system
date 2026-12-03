import { describe, expect, it } from "vitest"

import {
  toPeriodInput,
  validatePeriod,
} from "@/features/routine/model/periodForm"

const form = {
  subjectId: "math",
  day: "SUNDAY",
  startsAt: "09:00",
  endsAt: "09:45",
} as const

describe("validatePeriod", () => {
  it("accepts a complete period", () => {
    expect(validatePeriod(form)).toEqual({})
  })

  it.each(["09:00", "08:30"])("rejects an end at %s", (endsAt) => {
    expect(validatePeriod({ ...form, endsAt })).toHaveProperty("endsAt")
  })

  it("asks for every missing value", () => {
    const errors = validatePeriod({
      ...form,
      subjectId: "",
      startsAt: "",
      endsAt: "",
    })
    expect(Object.keys(errors)).toEqual(["subjectId", "startsAt", "endsAt"])
  })
})

describe("toPeriodInput", () => {
  it("adds the seconds", () => {
    expect(toPeriodInput(form)).toMatchObject({
      startsAt: "09:00:00",
      endsAt: "09:45:00",
    })
  })
})
