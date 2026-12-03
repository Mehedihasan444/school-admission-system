import { messages } from "@/shared/i18n/messages.bn"

import type { PeriodInput, WeekDay } from "./types"

export interface PeriodForm {
  subjectId: string
  day: WeekDay
  startsAt: string
  endsAt: string
}

export type PeriodFormErrors = Partial<Record<keyof PeriodForm, string>>

export function validatePeriod(form: PeriodForm): PeriodFormErrors {
  const errors: PeriodFormErrors = {}
  if (!form.subjectId) {
    errors.subjectId = messages.routine.subjectRequired
  }
  if (!form.startsAt) {
    errors.startsAt = messages.routine.timeRequired
  }
  if (!form.endsAt) {
    errors.endsAt = messages.routine.timeRequired
  } else if (form.startsAt >= form.endsAt) {
    errors.endsAt = messages.routine.endsBeforeStart
  }
  return errors
}

/** Time inputs give `09:30`; the API expects seconds as well. */
export function toPeriodInput(form: PeriodForm): PeriodInput {
  return {
    ...form,
    startsAt: `${form.startsAt}:00`,
    endsAt: `${form.endsAt}:00`,
  }
}
