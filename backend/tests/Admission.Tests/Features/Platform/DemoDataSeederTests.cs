using Admission.Infrastructure.Persistence;
using Admission.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Admission.Tests.Features.Platform;

[Collection("Postgres")]
public class DemoDataSeederTests(PostgresFixture fixture) : PostgresTestBase(fixture)
{
  [Fact]
  public async Task ParallelSeedsFillAnEmptyDatabaseOnce()
  {
    await Task.WhenAll(SeedAsync(), SeedAsync(), SeedAsync());

    await using var db = Fixture.CreateDbContext();
    var names = await db.Classes.Select(c => c.Name).ToListAsync();
    Assert.NotEmpty(names);
    Assert.Equal(names.Distinct().Count(), names.Count);
  }

  [Fact]
  public async Task ExistingClassesAreLeftAlone()
  {
    var api = new TestClient(Factory.CreateClient());
    await api.CreateClassAsync("Existing Class", 5);

    await SeedAsync();

    Assert.Equal("Existing Class", Assert.Single(await api.ListClassesAsync()).Name);
  }

  private async Task SeedAsync()
  {
    await using var db = Fixture.CreateDbContext();
    await new DemoDataSeeder(db, TimeProvider.System).SeedAsync(CancellationToken.None);
  }
}
