using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Common.Paging;
using Admission.Features.Students.Application;
using Admission.Features.Students.Contracts;

namespace Admission.Features.Students.Endpoints;

public static class ListStudentsEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/students", Handle)
          .RequireStaff()
          .WithName("ListStudents")
          .WithSummary("Search admitted students")
          .WithTags("Students")
          .Produces<PagedResponse<StudentResponse>>()
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

  private static async Task<IResult> Handle(
      string? search,
      Guid? classId,
      int? page,
      int? pageSize,
      StudentQueryService students,
      CancellationToken ct) =>
      Results.Ok(await students.GetPageAsync(search, classId, new PageRequest(page, pageSize), ct));
}
