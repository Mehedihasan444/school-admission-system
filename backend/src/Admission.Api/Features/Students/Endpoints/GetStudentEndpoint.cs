using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Students.Application;
using Admission.Features.Students.Contracts;

namespace Admission.Features.Students.Endpoints;

public static class GetStudentEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/students/{id:guid}", Handle)
          .RequireStaff()
          .WithName("GetStudent")
          .WithSummary("Get one student")
          .WithTags("Students")
          .Produces<StudentResponse>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid id, StudentQueryService students, CancellationToken ct) =>
      Results.Ok(await students.GetAsync(id, ct));
}
