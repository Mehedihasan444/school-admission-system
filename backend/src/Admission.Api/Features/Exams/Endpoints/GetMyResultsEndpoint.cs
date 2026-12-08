using Admission.Common.Auth;
using Admission.Features.Exams.Application;
using Admission.Features.Exams.Contracts;

namespace Admission.Features.Exams.Endpoints;

public static class GetMyResultsEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/me/results", Handle)
          .RequireStudent()
          .WithName("GetMyResults")
          .WithSummary("Get the signed-in student's published results")
          .WithTags("Exams")
          .Produces<IReadOnlyList<MyExamResponse>>();

  private static async Task<IResult> Handle(CurrentUser currentUser, ResultQueryService results, CancellationToken ct) =>
      Results.Ok(await results.GetForStudentAsync(currentUser.Id, ct));
}
