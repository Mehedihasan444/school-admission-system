using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Fees.Application;
using Admission.Features.Fees.Contracts;

namespace Admission.Features.Fees.Endpoints;

public static class RecordPaymentEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapPost("/fees/{id:guid}/payments", Handle)
          .RequireAdmin()
          .WithName("RecordPayment")
          .WithSummary("Record that a student paid a fee")
          .WithTags("Fees")
          .Produces<PaymentResponse>(StatusCodes.Status201Created)
          .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
          .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

  private static async Task<IResult> Handle(
      Guid id,
      RecordPaymentRequest request,
      PaymentService payments,
      CancellationToken ct) =>
      Results.Json(await payments.RecordAsync(id, request, ct), statusCode: StatusCodes.Status201Created);
}
