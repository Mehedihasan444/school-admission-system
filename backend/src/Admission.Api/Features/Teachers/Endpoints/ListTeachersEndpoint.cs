using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Common.Paging;
using Admission.Features.Teachers.Application;
using Admission.Features.Teachers.Contracts;

namespace Admission.Features.Teachers.Endpoints;

public static class ListTeachersEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/teachers", Handle)
          .RequireAdmin()
          .WithName("ListTeachers")
          .WithSummary("Search teachers")
          .WithTags("Teachers")
          .Produces<PagedResponse<TeacherResponse>>()
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

  private static async Task<IResult> Handle(
      string? search,
      int? page,
      int? pageSize,
      TeacherQueryService teachers,
      CancellationToken ct) =>
      Results.Ok(await teachers.GetPageAsync(search, new PageRequest(page, pageSize), ct));
}
