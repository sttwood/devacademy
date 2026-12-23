using System.Net;
using DevAcademy.Api;
using DevAcademy.Api.Logging;
using DevAcademy.Api.Security;
using DevAcademy.Application;
using DevAcademy.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:5100");
builder.WebHost.ConfigureKestrel(server => server.Limits.MaxRequestBodySize = 4096);
builder.Logging.ClearProviders();
builder.Logging.AddFilter("Microsoft", LogLevel.Error);
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context => context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier);
builder.Services.Configure<Microsoft.AspNetCore.Routing.RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow);
builder.Services.AddOpenApi();
builder.Services.AddSingleton(_ => FoundationOptions.FromConfiguration(builder.Configuration, builder.Environment.ContentRootPath));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton(services =>
{
    var settings = services.GetRequiredService<FoundationOptions>();
    settings.ValidateDataBoundary();
    var accessor = services.GetRequiredService<IHttpContextAccessor>();
    return new BoundedFileLoggerProvider(Path.Combine(settings.DataDirectory, "logs"), services.GetRequiredService<TimeProvider>(), getTraceId: () => accessor.HttpContext?.TraceIdentifier);
});
builder.Services.AddSingleton<ILoggerProvider>(services => services.GetRequiredService<BoundedFileLoggerProvider>());
builder.Services.AddSingleton(services => new LocalSessions(services.GetRequiredService<TimeProvider>(), services.GetRequiredService<FoundationOptions>().PairingCode));
builder.Services.AddDbContext<AcademyDbContext>((services, options) =>
{
    var settings = services.GetRequiredService<FoundationOptions>();
    var connection = new SqliteConnectionStringBuilder { DataSource = Path.Combine(settings.DataDirectory, "devacademy.db"), ForeignKeys = true, Pooling = false, DefaultTimeout = 5, Mode = SqliteOpenMode.ReadWrite };
    options.UseSqlite(connection.ToString());
});
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<FoundationService>();
builder.Services.AddScoped<DatabaseInitializer>();
var app = builder.Build();
var configuration = app.Services.GetRequiredService<FoundationOptions>();
configuration.ValidateDataBoundary();
Directory.CreateDirectory(configuration.DataDirectory);
await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync(CancellationToken.None);
}

app.UseExceptionHandler(error => error.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await Results.Problem(title: "The operation could not be completed.", statusCode: 500, extensions: new Dictionary<string, object?> { ["traceId"] = context.TraceIdentifier }).ExecuteAsync(context);
}));
app.Use(async (context, next) =>
{
    context.TraceIdentifier = Guid.NewGuid().ToString("N");
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    if (context.Request.Host.Value != FoundationOptions.Authority)
    {
        context.RequestServices.GetRequiredService<ILogger<Program>>().LogWarning(new EventId(101), "Host rejected.");
        await Results.Problem(statusCode: 400, title: "Invalid host.").ExecuteAsync(context);
        return;
    }
    if (context.Connection.RemoteIpAddress is not { } address || !IPAddress.IsLoopback(address))
    {
        context.RequestServices.GetRequiredService<ILogger<Program>>().LogWarning(new EventId(102), "Connection rejected.");
        await Results.Problem(statusCode: 403, title: "Loopback access required.").ExecuteAsync(context);
        return;
    }
    if (context.Request.Headers.TryGetValue("Origin", out var origin) && origin != FoundationOptions.Origin)
    {
        context.RequestServices.GetRequiredService<ILogger<Program>>().LogWarning(new EventId(103), "Origin rejected.");
        await Results.Problem(statusCode: 403, title: "Origin is not permitted.").ExecuteAsync(context);
        return;
    }
    var mutation = context.Request.Method is not ("GET" or "HEAD" or "OPTIONS");
    if (mutation && context.Request.Headers.Origin != FoundationOptions.Origin)
    {
        context.RequestServices.GetRequiredService<ILogger<Program>>().LogWarning(new EventId(103), "Origin rejected.");
        await Results.Problem(statusCode: 403, title: "Origin is required.").ExecuteAsync(context);
        return;
    }
    if (context.Request.Path.Value is "/api/v1/health/live" or "/api/v1/session/pair")
    {
        await next(context);
        return;
    }
    var sessions = context.RequestServices.GetRequiredService<LocalSessions>();
    var session = sessions.Find(context.Request.Cookies[LocalSessions.CookieName]);
    if (session is null)
    {
        context.RequestServices.GetRequiredService<ILogger<Program>>().LogWarning(new EventId(104), "Session required.");
        await Results.Problem(statusCode: 401, title: "Local pairing is required.").ExecuteAsync(context);
        return;
    }
    if (mutation && !LocalSessions.Matches(context.Request.Headers["X-CSRF-Token"], session.CsrfToken))
    {
        context.RequestServices.GetRequiredService<ILogger<Program>>().LogWarning(new EventId(105), "CSRF rejected.");
        await Results.Problem(statusCode: 403, title: "CSRF validation failed.").ExecuteAsync(context);
        return;
    }
    context.Items[typeof(LocalSession)] = session;
    await next(context);
});

app.MapGet("/api/v1/health/live", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/v1/health/ready", async (HttpContext context, FoundationService foundation, FoundationOptions options, BoundedFileLoggerProvider logs, CancellationToken cancellationToken) =>
    await IsReady(context, foundation, options, logs, cancellationToken) ? Results.Ok(new { status = "ready", database = "sqlite" }) : Results.Problem(statusCode: 503, title: "Local persistence or logging is unavailable."));
app.MapGet("/api/v1/foundation", async (HttpContext context, FoundationService foundation, FoundationOptions options, BoundedFileLoggerProvider logs, CancellationToken cancellationToken) =>
    await IsReady(context, foundation, options, logs, cancellationToken) ? Results.Ok(new { status = "ready", database = "sqlite", capabilities = DisabledCapabilities() }) : Results.Problem(statusCode: 503, title: "Local persistence or logging is unavailable."));
app.MapGet("/api/v1/capabilities", () => Results.Ok(DisabledCapabilities()));
app.MapPost("/api/v1/session/pair", async (PairRequest request, HttpContext context, FoundationService foundation, LocalSessions sessions, CancellationToken cancellationToken) =>
{
    if (sessions.PairingRateLimited)
    {
        return Results.Problem(statusCode: 429, title: "Pairing attempts exceeded. Restart with a new code.");
    }
    if (request.Code is null || request.Code.Length > 128)
    {
        return Results.Problem(statusCode: 400, title: "A valid pairing code is required.");
    }
    var profileId = await foundation.GetLocalProfileIdAsync(cancellationToken);
    var session = sessions.Pair(request.Code, profileId);
    if (session is null)
    {
        return Results.Problem(statusCode: 401, title: "Pairing code is invalid, expired or already used.");
    }
    context.Response.Cookies.Append(LocalSessions.CookieName, session.Token, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Strict, Secure = context.Request.IsHttps, Path = "/", MaxAge = TimeSpan.FromHours(8), IsEssential = true });
    return Results.Ok(new { session.CsrfToken, session.ProfileId, theme = await foundation.GetThemeAsync(session.ProfileId, cancellationToken) });
});
app.MapGet("/api/v1/session", async (HttpContext context, FoundationService foundation, CancellationToken cancellationToken) =>
{
    var session = RequiredSession(context);
    return Results.Ok(new { session.CsrfToken, session.ProfileId, theme = await foundation.GetThemeAsync(session.ProfileId, cancellationToken) });
});
app.MapDelete("/api/v1/session", (HttpContext context, LocalSessions sessions) =>
{
    var session = RequiredSession(context);
    sessions.Revoke(session.Token);
    context.Response.Cookies.Delete(LocalSessions.CookieName, new CookieOptions { Path = "/", SameSite = SameSiteMode.Strict });
    return Results.NoContent();
});
app.MapGet("/api/v1/settings/theme", async (HttpContext context, FoundationService foundation, CancellationToken cancellationToken) =>
{
    var session = RequiredSession(context);
    var theme = await foundation.GetThemeAsync(session.ProfileId, cancellationToken);
    return theme is null ? Results.NotFound() : Results.Ok(new { theme });
});
app.MapPut("/api/v1/settings/theme", async (ThemeRequest request, HttpContext context, FoundationService foundation, CancellationToken cancellationToken) =>
{
    if (!DevAcademy.Domain.ThemePreference.IsValid(request.Theme))
    {
        return Results.Problem(statusCode: 400, title: "Theme must be light, dark or system.");
    }
    var session = RequiredSession(context);
    return await foundation.SaveThemeAsync(session.ProfileId, request.Theme, cancellationToken) ? Results.Ok(new { request.Theme }) : Results.NotFound();
});
app.MapOpenApi("/api/v1/openapi/{documentName}.json");
app.Run();

static LocalSession RequiredSession(HttpContext context) => context.Items[typeof(LocalSession)] as LocalSession ?? throw new InvalidOperationException("Session middleware was not applied.");
static async Task<bool> IsReady(HttpContext context, FoundationService foundation, FoundationOptions options, BoundedFileLoggerProvider logs, CancellationToken cancellationToken)
{
    if (!logs.IsHealthy || !File.Exists(Path.Combine(options.DataDirectory, "devacademy.db")))
    {
        return false;
    }
    try
    {
        var ownerId = RequiredSession(context).ProfileId;
        if (await foundation.GetLocalProfileIdAsync(cancellationToken) != ownerId)
        {
            return false;
        }
        var theme = await foundation.GetThemeAsync(ownerId, cancellationToken);
        return DevAcademy.Domain.ThemePreference.IsValid(theme);
    }
    catch (Exception error) when (error is System.Data.Common.DbException or InvalidOperationException or IOException)
    {
        context.RequestServices.GetRequiredService<ILogger<Program>>().LogError(new EventId(201), error, "Readiness failed.");
        return false;
    }
}
static object[] DisabledCapabilities() => [new { id = "sql-lab", state = "disabled", reason = "Deferred to an approved phase" }, new { id = "runner", state = "disabled", reason = "Deferred to an approved phase" }, new { id = "mqtt-lab", state = "disabled", reason = "Deferred to an approved phase" }];
public sealed record PairRequest(string? Code);
public sealed record ThemeRequest(string? Theme);
public partial class Program;
