namespace Admission.Common.Errors;

public sealed class AppException(int status, string code, string message) : Exception(message)
{
  public int Status { get; } = status;
  public string Code { get; } = code;

  public static AppException ValidationError(string field, string reason) =>
      new(400, ErrorCodes.ValidationError, $"{field}: {reason}");

  public static AppException InvalidStudentId() =>
      new(400, ErrorCodes.InvalidStudentId, ErrorMessages.InvalidStudentId);

  public static AppException ClassNotFound() =>
      new(404, ErrorCodes.ClassNotFound, ErrorMessages.ClassNotFound);

  public static AppException HoldNotFound() =>
      new(404, ErrorCodes.HoldNotFound, ErrorMessages.HoldNotFound);

  public static AppException StudentNotFound() =>
      new(404, ErrorCodes.StudentNotFound, ErrorMessages.StudentNotFound);

  public static AppException TeacherNotFound() =>
      new(404, ErrorCodes.TeacherNotFound, ErrorMessages.TeacherNotFound);

  public static AppException SectionNotFound() =>
      new(404, ErrorCodes.SectionNotFound, ErrorMessages.SectionNotFound);

  public static AppException SubjectNotFound() =>
      new(404, ErrorCodes.SubjectNotFound, ErrorMessages.SubjectNotFound);

  public static AppException PeriodNotFound() =>
      new(404, ErrorCodes.PeriodNotFound, ErrorMessages.PeriodNotFound);

  public static AppException SectionNameTaken() =>
      new(409, ErrorCodes.SectionNameTaken, ErrorMessages.SectionNameTaken);

  public static AppException SubjectNameTaken() =>
      new(409, ErrorCodes.SubjectNameTaken, ErrorMessages.SubjectNameTaken);

  public static AppException SectionInUse() =>
      new(409, ErrorCodes.SectionInUse, ErrorMessages.SectionInUse);

  public static AppException SubjectInUse() =>
      new(409, ErrorCodes.SubjectInUse, ErrorMessages.SubjectInUse);

  public static AppException SubjectHasNoTeacher() =>
      new(409, ErrorCodes.SubjectHasNoTeacher, ErrorMessages.SubjectHasNoTeacher);

  public static AppException StudentNotInClass() =>
      new(409, ErrorCodes.StudentNotInClass, ErrorMessages.StudentNotInClass);

  public static AppException SectionBusy() =>
      new(409, ErrorCodes.SectionBusy, ErrorMessages.SectionBusy);

  public static AppException TeacherBusy() =>
      new(409, ErrorCodes.TeacherBusy, ErrorMessages.TeacherBusy);

  public static AppException NotYourSection() =>
      new(403, ErrorCodes.NotYourSection, ErrorMessages.NotYourSection);

  public static AppException StudentNotInSection() =>
      new(409, ErrorCodes.StudentNotInSection, ErrorMessages.StudentNotInSection);

  public static AppException NotYourSubject() =>
      new(403, ErrorCodes.NotYourSubject, ErrorMessages.NotYourSubject);

  public static AppException ExamNotFound() =>
      new(404, ErrorCodes.ExamNotFound, ErrorMessages.ExamNotFound);

  public static AppException ExamNameTaken() =>
      new(409, ErrorCodes.ExamNameTaken, ErrorMessages.ExamNameTaken);

  public static AppException ExamHasMarks() =>
      new(409, ErrorCodes.ExamHasMarks, ErrorMessages.ExamHasMarks);

  public static AppException ExamPublished() =>
      new(409, ErrorCodes.ExamPublished, ErrorMessages.ExamPublished);

  public static AppException ExamNotPublished() =>
      new(409, ErrorCodes.ExamNotPublished, ErrorMessages.ExamNotPublished);

  public static AppException MarksIncomplete() =>
      new(409, ErrorCodes.MarksIncomplete, ErrorMessages.MarksIncomplete);

  public static AppException FeeNotFound() =>
      new(404, ErrorCodes.FeeNotFound, ErrorMessages.FeeNotFound);

  public static AppException PaymentNotFound() =>
      new(404, ErrorCodes.PaymentNotFound, ErrorMessages.PaymentNotFound);

  public static AppException FeeTitleTaken() =>
      new(409, ErrorCodes.FeeTitleTaken, ErrorMessages.FeeTitleTaken);

  public static AppException FeeHasPayments() =>
      new(409, ErrorCodes.FeeHasPayments, ErrorMessages.FeeHasPayments);

  public static AppException FeeAlreadyPaid() =>
      new(409, ErrorCodes.FeeAlreadyPaid, ErrorMessages.FeeAlreadyPaid);

  public static AppException NoticeNotFound() =>
      new(404, ErrorCodes.NoticeNotFound, ErrorMessages.NoticeNotFound);

  public static AppException ClassFull() =>
      new(409, ErrorCodes.ClassFull, ErrorMessages.ClassFull);

  public static AppException AlreadyApplied() =>
      new(409, ErrorCodes.AlreadyApplied, ErrorMessages.AlreadyApplied);

  public static AppException HoldExpired() =>
      new(409, ErrorCodes.HoldExpired, ErrorMessages.HoldExpired);

  public static AppException HoldCancelled() =>
      new(409, ErrorCodes.HoldCancelled, ErrorMessages.HoldCancelled);

  public static AppException HoldAlreadyConfirmed() =>
      new(409, ErrorCodes.HoldAlreadyConfirmed, ErrorMessages.HoldAlreadyConfirmed);

  public static AppException Unauthenticated() =>
      new(401, ErrorCodes.Unauthenticated, ErrorMessages.Unauthenticated);

  public static AppException InvalidCredentials() =>
      new(401, ErrorCodes.InvalidCredentials, ErrorMessages.InvalidCredentials);

  public static AppException DemoNotAvailable() =>
      new(404, ErrorCodes.DemoNotAvailable, ErrorMessages.DemoNotAvailable);

  public static AppException EmailTaken() =>
      new(409, ErrorCodes.EmailTaken, ErrorMessages.EmailTaken);

  public static AppException StudentIdTaken() =>
      new(409, ErrorCodes.StudentIdTaken, ErrorMessages.StudentIdTaken);

  public static AppException InternalError() =>
      new(500, ErrorCodes.InternalError, ErrorMessages.InternalError);
}
