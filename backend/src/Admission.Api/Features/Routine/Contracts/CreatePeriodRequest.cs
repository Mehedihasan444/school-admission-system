namespace Admission.Features.Routine.Contracts;

public sealed record CreatePeriodRequest(Guid? SubjectId, DayOfWeek? Day, TimeOnly? StartsAt, TimeOnly? EndsAt);
