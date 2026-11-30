using Admission.Common.Errors;
using Admission.Common.Validation;
using Admission.Domain;
using Admission.Features.Sections.Contracts;
using Admission.Infrastructure.Persistence;
using Admission.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Admission.Features.Sections.Application;

public sealed class SectionEditor(AdmissionDbContext db, SectionQueryService sections)
{
  private const int MaxNameLength = 50;

  public async Task<SectionResponse> CreateAsync(Guid classId, SectionRequest request, CancellationToken ct)
  {
    var name = ProfileRules.RequireText("name", request.Name, MaxNameLength);
    if (!await db.Classes.AnyAsync(c => c.Id == classId, ct))
      throw AppException.ClassNotFound();

    var section = new Section { Id = Guid.CreateVersion7(), ClassId = classId, Name = name };
    db.Sections.Add(section);
    await SaveAsync(ct);
    return await sections.GetAsync(section.Id, ct);
  }

  public async Task<SectionResponse> RenameAsync(Guid id, SectionRequest request, CancellationToken ct)
  {
    var name = ProfileRules.RequireText("name", request.Name, MaxNameLength);
    var section = await db.Sections.FirstOrDefaultAsync(s => s.Id == id, ct)
        ?? throw AppException.SectionNotFound();

    section.Name = name;
    await SaveAsync(ct);
    return await sections.GetAsync(id, ct);
  }

  public async Task DeleteAsync(Guid id, CancellationToken ct)
  {
    try
    {
      if (await db.Sections.Where(s => s.Id == id).ExecuteDeleteAsync(ct) == 0)
        throw AppException.SectionNotFound();
    }
    catch (PostgresException ex) when (ex.ViolatesForeignKey())
    {
      throw AppException.SectionInUse();
    }
  }

  private async Task SaveAsync(CancellationToken ct)
  {
    try
    {
      await db.SaveChangesAsync(ct);
    }
    catch (DbUpdateException ex) when (ex.ViolatesConstraint(SectionConfiguration.NameIndex))
    {
      throw AppException.SectionNameTaken();
    }
  }
}
