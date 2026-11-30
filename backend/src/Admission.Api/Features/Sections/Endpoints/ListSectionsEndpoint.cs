using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Sections.Application;
using Admission.Features.Sections.Contracts;

namespace Admission.Features.Sections.Endpoints;

public static class ListSectionsEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/classes/{classId:guid}/sections", Handle)
          .RequireStaff()
          .WithName("ListSections")
          .WithSummary("List the sections of a class")
          .WithTags("Sections")
          .Produces<IReadOnlyList<SectionResponse>>()
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(Guid classId, SectionQueryService sections, CancellationToken ct) =>
      Results.Ok(await sections.GetSectionsAsync(classId, ct));
}
