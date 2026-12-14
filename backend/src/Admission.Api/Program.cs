using Admission.Common.Auth;
using Admission.Features.Attendance;
using Admission.Features.Auth;
using Admission.Features.Classes;
using Admission.Features.Dashboard;
using Admission.Features.Exams;
using Admission.Features.Fees;
using Admission.Features.Holds;
using Admission.Features.Notices;
using Admission.Features.Routine;
using Admission.Features.Sections;
using Admission.Features.Students;
using Admission.Features.Subjects;
using Admission.Features.Teachers;
using Admission.Infrastructure.Persistence;
using Admission.Common;
using Admission.Common.Http;
using Admission.Common.OpenApi;
using Admission.Common.Options;
using Admission.Common.RateLimiting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddAppLogging();

builder.Services
    .AddPersistence(builder.Configuration)
    .AddSharedInfrastructure(builder.Configuration)
    .AddAppAuthentication(builder.Configuration)
    .AddApiDocumentation()
    .AddRequestRateLimiting()
    .AddAuthModule()
    .AddClassesModule()
    .AddHoldsModule()
    .AddStudentsModule()
    .AddTeachersModule()
    .AddSectionsModule()
    .AddSubjectsModule()
    .AddRoutineModule()
    .AddAttendanceModule()
    .AddExamsModule()
    .AddFeesModule()
    .AddNoticesModule()
    .AddDashboardModule();

builder.Services.Configure<JsonOptions>(options =>
{
  // Hold statuses travel as upper-case contract values: HELD, CONFIRMED,
  // EXPIRED, CANCELLED.
  options.SerializerOptions.Converters.Add(
      new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper));
});

// Malformed JSON should reach our exception handler in every environment.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);

var app = builder.Build();

// Validate configured options and fail fast instead of on the first request.
_ = app.Services.GetRequiredService<IOptions<AdmissionOptions>>().Value;

var logger = app.Services.GetRequiredService<ILogger<DatabaseInitializer>>();
await app.InitializeDatabaseAsync(logger, app.Lifetime.ApplicationStopping);
await app.EnsureAdminAccountAsync(app.Lifetime.ApplicationStopping);
app.UseSharedMiddleware();
app.MapAuthEndpoints()
    .MapClassesEndpoints()
    .MapHoldsEndpoints()
    .MapStudentsEndpoints()
    .MapTeachersEndpoints()
    .MapSectionsEndpoints()
    .MapSubjectsEndpoints()
    .MapRoutineEndpoints()
    .MapAttendanceEndpoints()
    .MapExamsEndpoints()
    .MapFeesEndpoints()
    .MapNoticesEndpoints()
    .MapDashboardEndpoints();
app.MapApiDocumentation();
app.MapGet("/health", HealthEndpoint.Handle).ExcludeFromDescription();
app.Run();

public partial class Program;
