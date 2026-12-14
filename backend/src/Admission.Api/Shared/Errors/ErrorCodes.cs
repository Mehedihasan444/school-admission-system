namespace Admission.Common.Errors;

public static class ErrorCodes
{
  public const string ValidationError = "VALIDATION_ERROR";
  public const string InvalidStudentId = "INVALID_STUDENT_ID";
  public const string ClassNotFound = "CLASS_NOT_FOUND";
  public const string HoldNotFound = "HOLD_NOT_FOUND";
  public const string StudentNotFound = "STUDENT_NOT_FOUND";
  public const string TeacherNotFound = "TEACHER_NOT_FOUND";
  public const string SectionNotFound = "SECTION_NOT_FOUND";
  public const string SubjectNotFound = "SUBJECT_NOT_FOUND";
  public const string PeriodNotFound = "PERIOD_NOT_FOUND";
  public const string SectionNameTaken = "SECTION_NAME_TAKEN";
  public const string SubjectNameTaken = "SUBJECT_NAME_TAKEN";
  public const string SectionInUse = "SECTION_IN_USE";
  public const string SubjectInUse = "SUBJECT_IN_USE";
  public const string SubjectHasNoTeacher = "SUBJECT_HAS_NO_TEACHER";
  public const string StudentNotInClass = "STUDENT_NOT_IN_CLASS";
  public const string SectionBusy = "SECTION_BUSY";
  public const string TeacherBusy = "TEACHER_BUSY";
  public const string NotYourSection = "NOT_YOUR_SECTION";
  public const string StudentNotInSection = "STUDENT_NOT_IN_SECTION";
  public const string NotYourSubject = "NOT_YOUR_SUBJECT";
  public const string ExamNotFound = "EXAM_NOT_FOUND";
  public const string ExamNameTaken = "EXAM_NAME_TAKEN";
  public const string ExamHasMarks = "EXAM_HAS_MARKS";
  public const string ExamPublished = "EXAM_PUBLISHED";
  public const string ExamNotPublished = "EXAM_NOT_PUBLISHED";
  public const string MarksIncomplete = "MARKS_INCOMPLETE";
  public const string FeeNotFound = "FEE_NOT_FOUND";
  public const string PaymentNotFound = "PAYMENT_NOT_FOUND";
  public const string FeeTitleTaken = "FEE_TITLE_TAKEN";
  public const string FeeHasPayments = "FEE_HAS_PAYMENTS";
  public const string FeeAlreadyPaid = "FEE_ALREADY_PAID";
  public const string NoticeNotFound = "NOTICE_NOT_FOUND";
  public const string ClassFull = "CLASS_FULL";
  public const string AlreadyApplied = "ALREADY_APPLIED";
  public const string HoldExpired = "HOLD_EXPIRED";
  public const string HoldCancelled = "HOLD_CANCELLED";
  public const string HoldAlreadyConfirmed = "HOLD_ALREADY_CONFIRMED";
  public const string Unauthenticated = "UNAUTHENTICATED";
  public const string Forbidden = "FORBIDDEN";
  public const string InvalidCredentials = "INVALID_CREDENTIALS";
  public const string EmailTaken = "EMAIL_TAKEN";
  public const string StudentIdTaken = "STUDENT_ID_TAKEN";
  public const string RateLimited = "RATE_LIMITED";
  public const string InternalError = "INTERNAL_ERROR";
}
