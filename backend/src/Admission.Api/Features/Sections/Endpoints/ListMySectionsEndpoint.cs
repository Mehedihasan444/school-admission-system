using Admission.Common.Auth;
using Admission.Features.Sections.Application;
using Admission.Features.Sections.Contracts;

namespace Admission.Features.Sections.Endpoints;

public static class ListMySectionsEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/me/sections", Handle)
          .RequireTeacher()
          .WithName("ListMySections")
          .WithSummary("List the sections in the signed-in teacher's routine")
          .WithTags("Sections")
          .Produces<IReadOnlyList<MySectionResponse>>();

  private static async Task<IResult> Handle(CurrentUser currentUser, SectionQueryService sections, CancellationToken ct) =>
      Results.Ok(await sections.GetForTeacherAsync(currentUser.Id, ct));
}
