using Admission.Common.Auth;
using Admission.Common.Errors;
using Admission.Features.Fees.Application;

namespace Admission.Features.Fees.Endpoints;

public static class VoidPaymentEndpoint
{
  public static void Map(IEndpointRouteBuilder app) =>
      app.MapDelete("/payments/{receiptNo:long}", Handle)
          .RequireAdmin()
          .WithName("VoidPayment")
          .WithSummary("Void a payment recorded by mistake")
          .WithTags("Fees")
          .Produces(StatusCodes.Status204NoContent)
          .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

  private static async Task<IResult> Handle(long receiptNo, PaymentService payments, CancellationToken ct)
  {
    await payments.VoidAsync(receiptNo, ct);
    return Results.NoContent();
  }
}
