using Admission.Common.Errors;
using Admission.Common.Validation;
using Admission.Domain;
using Admission.Features.Fees.Contracts;
using Admission.Infrastructure.Persistence;
using Admission.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Admission.Features.Fees.Application;

public sealed class FeeEditor(AdmissionDbContext db, FeeQueryService fees)
{
  private const int MaxTitleLength = 100;
  private const decimal MaxAmount = 1_000_000;

  public async Task<FeeResponse> CreateAsync(Guid classId, CreateFeeRequest request, CancellationToken ct)
  {
    var fee = new Fee
    {
      Id = Guid.CreateVersion7(),
      ClassId = classId,
      Title = ProfileRules.RequireText("title", request.Title, MaxTitleLength),
      Amount = RequireAmount(request.Amount),
      DueOn = request.DueOn ?? throw AppException.ValidationError("dueOn", "must be a date such as 2026-12-22")
    };
    if (!await db.Classes.AnyAsync(c => c.Id == classId, ct))
      throw AppException.ClassNotFound();

    db.Fees.Add(fee);
    try
    {
      await db.SaveChangesAsync(ct);
    }
    catch (DbUpdateException ex) when (ex.ViolatesConstraint(FeeConfiguration.TitleIndex))
    {
      throw AppException.FeeTitleTaken();
    }

    return await fees.GetAsync(fee.Id, ct);
  }

  public async Task DeleteAsync(Guid id, CancellationToken ct)
  {
    try
    {
      if (await db.Fees.Where(f => f.Id == id).ExecuteDeleteAsync(ct) == 0)
        throw AppException.FeeNotFound();
    }
    catch (PostgresException ex) when (ex.ViolatesForeignKey())
    {
      throw AppException.FeeHasPayments();
    }
  }

  private static decimal RequireAmount(decimal? value) =>
      value is { } amount and > 0 and <= MaxAmount && decimal.Round(amount, 2) == amount
          ? amount
          : throw AppException.ValidationError("amount", $"must be more than 0 and at most {MaxAmount}, with two decimals");
}
