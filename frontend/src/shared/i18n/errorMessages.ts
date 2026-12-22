import { isApiError } from "@/shared/api/ApiError"
import { messages } from "@/shared/i18n/messages.bn"

export const errorMessages: Record<string, string> = {
  CLASS_FULL: messages.errors.classFull,
  HOLD_EXPIRED: messages.errors.holdExpired,
  ALREADY_APPLIED: messages.errors.alreadyApplied,
  INVALID_STUDENT_ID: messages.errors.invalidStudentId,
  VALIDATION_ERROR: messages.errors.validationError,
  CLASS_NOT_FOUND: messages.errors.classNotFound,
  STUDENT_NOT_FOUND: messages.errors.studentNotFound,
  TEACHER_NOT_FOUND: messages.errors.teacherNotFound,
  SECTION_NOT_FOUND: messages.errors.sectionNotFound,
  SUBJECT_NOT_FOUND: messages.errors.subjectNotFound,
  PERIOD_NOT_FOUND: messages.errors.periodNotFound,
  SECTION_NAME_TAKEN: messages.errors.sectionNameTaken,
  SUBJECT_NAME_TAKEN: messages.errors.subjectNameTaken,
  SECTION_IN_USE: messages.errors.sectionInUse,
  SUBJECT_IN_USE: messages.errors.subjectInUse,
  SUBJECT_HAS_NO_TEACHER: messages.errors.subjectHasNoTeacher,
  STUDENT_NOT_IN_CLASS: messages.errors.studentNotInClass,
  SECTION_BUSY: messages.errors.sectionBusy,
  TEACHER_BUSY: messages.errors.teacherBusy,
  NOT_YOUR_SECTION: messages.errors.notYourSection,
  STUDENT_NOT_IN_SECTION: messages.errors.studentNotInSection,
  NOT_YOUR_SUBJECT: messages.errors.notYourSubject,
  EXAM_NOT_FOUND: messages.errors.examNotFound,
  EXAM_NAME_TAKEN: messages.errors.examNameTaken,
  EXAM_HAS_MARKS: messages.errors.examHasMarks,
  EXAM_PUBLISHED: messages.errors.examPublished,
  EXAM_NOT_PUBLISHED: messages.errors.examNotPublished,
  MARKS_INCOMPLETE: messages.errors.marksIncomplete,
  FEE_NOT_FOUND: messages.errors.feeNotFound,
  PAYMENT_NOT_FOUND: messages.errors.paymentNotFound,
  FEE_TITLE_TAKEN: messages.errors.feeTitleTaken,
  FEE_HAS_PAYMENTS: messages.errors.feeHasPayments,
  FEE_ALREADY_PAID: messages.errors.feeAlreadyPaid,
  NOTICE_NOT_FOUND: messages.errors.noticeNotFound,
  HOLD_NOT_FOUND: messages.errors.holdNotFound,
  HOLD_CANCELLED: messages.errors.holdCancelled,
  HOLD_ALREADY_CONFIRMED: messages.errors.holdAlreadyConfirmed,
  RATE_LIMITED: messages.errors.rateLimited,
  UNAUTHENTICATED: messages.errors.unauthenticated,
  FORBIDDEN: messages.errors.forbidden,
  INVALID_CREDENTIALS: messages.errors.invalidCredentials,
  DEMO_NOT_AVAILABLE: messages.errors.demoNotAvailable,
  EMAIL_TAKEN: messages.errors.emailTaken,
  STUDENT_ID_TAKEN: messages.errors.studentIdTaken,
  NETWORK: messages.errors.network,
}

export function toMessage(error: unknown): string {
  if (isApiError(error)) {
    return errorMessages[error.code] ?? messages.errors.unknown
  }
  return messages.errors.unknown
}
