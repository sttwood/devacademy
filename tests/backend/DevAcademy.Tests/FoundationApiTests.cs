using System.Net;
using System.Net.Http.Json;
using DevAcademy.Api;
using DevAcademy.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Xunit;

namespace DevAcademy.Tests;

public sealed class FoundationApiTests
{
    [Fact]
    public async Task Should_require_session_when_reading_foundation()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/foundation")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/health/live")).StatusCode);
    }

    [Fact]
    public async Task Should_reject_origin_and_host_when_browser_boundary_is_invalid()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        client.DefaultRequestHeaders.Host = "evil.invalid:5100";
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/api/v1/health/live")).StatusCode);
        client.DefaultRequestHeaders.Host = "127.0.0.1:5100";
        client.DefaultRequestHeaders.Remove("Origin");
        client.DefaultRequestHeaders.Add("Origin", "https://evil.invalid");
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/v1/session/pair", new { code = TestApplication.PairCode })).StatusCode);
    }

    [Fact]
    public async Task Should_require_csrf_and_valid_theme_when_changing_setting()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        var session = await Pair(client);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PutAsJsonAsync("/api/v1/settings/theme", new { theme = "dark" })).StatusCode);
        client.DefaultRequestHeaders.Add("X-CSRF-Token", session.CsrfToken);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync("/api/v1/settings/theme", new { theme = "purple" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync("/api/v1/settings/theme", new { theme = "dark" })).StatusCode);
        var theme = await client.GetFromJsonAsync<ThemeResponse>("/api/v1/settings/theme");
        Assert.Equal("dark", theme?.Theme);
    }

    [Fact]
    public async Task Should_revoke_session_when_logging_out()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        var session = await Pair(client);
        client.DefaultRequestHeaders.Add("X-CSRF-Token", session.CsrfToken);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync("/api/v1/session")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/session")).StatusCode);
    }

    [Fact]
    public async Task Should_preserve_setting_when_application_restarts()
    {
        var options = TestApplication.CreateOptions();
        using (var factory = new TestApplication(options))
        {
            using var client = factory.Client();
            var session = await Pair(client);
            client.DefaultRequestHeaders.Add("X-CSRF-Token", session.CsrfToken);
            Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync("/api/v1/settings/theme", new { theme = "light" })).StatusCode);
        }
        using (var restarted = new TestApplication(options))
        {
            using var client = restarted.Client();
            await Pair(client);
            var theme = await client.GetFromJsonAsync<ThemeResponse>("/api/v1/settings/theme");
            Assert.Equal("light", theme?.Theme);
        }
    }

    [Fact]
    public async Task Should_enforce_foreign_keys_and_retain_existing_rows_when_initializing_twice()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        await Pair(client);
        await using var scope = factory.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<AcademyDbContext>();
        var before = await database.LearnerProfiles.CountAsync();
        await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync(CancellationToken.None);
        Assert.Equal(before, await database.LearnerProfiles.CountAsync());
        var connection = database.Database.GetDbConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO UserSettings (LearnerProfileId, Key, Value) VALUES ($id, 'theme', 'dark')";
        var parameter = command.CreateParameter();
        parameter.ParameterName = "$id";
        parameter.Value = Guid.NewGuid().ToString();
        command.Parameters.Add(parameter);
        await Assert.ThrowsAsync<SqliteException>(() => command.ExecuteNonQueryAsync());
    }

    [Fact]
    public async Task Should_reject_extra_owner_fields_when_mutating_theme()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        var session = await Pair(client);
        client.DefaultRequestHeaders.Add("X-CSRF-Token", session.CsrfToken);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync("/api/v1/settings/theme", new { theme = "dark", profileId = Guid.NewGuid() })).StatusCode);
    }

    [Fact]
    public async Task Should_not_expose_execution_routes_when_paired()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        var session = await Pair(client);
        client.DefaultRequestHeaders.Add("X-CSRF-Token", session.CsrfToken);
        Assert.Equal(HttpStatusCode.NotFound, (await client.PostAsJsonAsync("/api/v1/sql/sessions", new { query = "SELECT 1" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.PostAsJsonAsync("/api/v1/jobs", new { source = "synthetic" })).StatusCode);
    }

    [Fact]
    public async Task Should_reject_forged_cookie_and_missing_origin_when_accessing_protected_routes()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        client.DefaultRequestHeaders.Add("Cookie", "devacademy.session=synthetic-forgery");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/settings/theme")).StatusCode);
        client.DefaultRequestHeaders.Remove("Cookie");
        client.DefaultRequestHeaders.Remove("Origin");
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/v1/session/pair", new { code = TestApplication.PairCode })).StatusCode);
    }

    [Fact]
    public async Task Should_refuse_unknown_database_schema_without_removing_existing_data()
    {
        var settings = TestApplication.CreateOptions();
        settings.ValidateDataBoundary();
        Directory.CreateDirectory(settings.DataDirectory);
        var connectionString = new SqliteConnectionStringBuilder { DataSource = Path.Combine(settings.DataDirectory, "devacademy.db"), ForeignKeys = true }.ToString();
        await using (var connection = new SqliteConnection(connectionString))
        {
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = "CREATE TABLE ExistingRecord (Id INTEGER PRIMARY KEY); INSERT INTO ExistingRecord VALUES (7);";
            await command.ExecuteNonQueryAsync();
        }
        await using var database = new AcademyDbContext(new DbContextOptionsBuilder<AcademyDbContext>().UseSqlite(connectionString).Options);
        var initializer = new DatabaseInitializer(database);
        await Assert.ThrowsAsync<InvalidOperationException>(() => initializer.InitializeAsync(CancellationToken.None));
        await database.Database.OpenConnectionAsync();
        await using var verify = database.Database.GetDbConnection().CreateCommand();
        verify.CommandText = "SELECT Id FROM ExistingRecord";
        Assert.Equal(7L, await verify.ExecuteScalarAsync());
    }

    [Fact]
    public async Task Should_report_unavailable_without_recreating_database_when_database_disappears()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        await Pair(client);
        var settings = factory.Services.GetRequiredService<FoundationOptions>();
        var path = Path.Combine(settings.DataDirectory, "devacademy.db");
        var movedPath = Path.Combine(settings.DataDirectory, "devacademy.offline.db");
        File.Move(path, movedPath);
        try
        {
            Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/api/v1/health/ready")).StatusCode);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/api/v1/foundation")).StatusCode);
            Assert.False(File.Exists(path));
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/health/live")).StatusCode);
        }
        finally { File.Move(movedPath, path); }
    }

    [Fact]
    public async Task Should_report_unavailable_when_profile_schema_is_missing()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        await Pair(client);
        await using var scope = factory.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<AcademyDbContext>();
        await database.Database.ExecuteSqlRawAsync("ALTER TABLE LearnerProfiles RENAME TO ExistingProfileBackup");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/api/v1/health/ready")).StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/api/v1/foundation")).StatusCode);
    }

    [Fact]
    public async Task Should_report_unavailable_when_log_writer_fails()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        await Pair(client);
        var settings = factory.Services.GetRequiredService<FoundationOptions>();
        var path = Path.Combine(settings.DataDirectory, "logs", "application.current.jsonl");
        using var lockedFile = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        factory.Services.GetRequiredService<ILoggerFactory>().CreateLogger("DevAcademy.Tests").LogError(new EventId(90), "synthetic failure");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/api/v1/health/ready")).StatusCode);
    }

    [Fact]
    public async Task Should_report_disabled_labs_when_foundation_is_ready()
    {
        using var factory = new TestApplication();
        using var client = factory.Client();
        await Pair(client);
        var response = await client.GetAsync("/api/v1/foundation");
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("disabled", body);
        Assert.DoesNotContain("connectionString", body);
        Assert.DoesNotContain("pairing", body);
    }

    private static async Task<SessionResponse> Pair(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/v1/session/pair", new { code = TestApplication.PairCode });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), value => value.Contains("httponly", StringComparison.OrdinalIgnoreCase) && value.Contains("samesite=strict", StringComparison.OrdinalIgnoreCase));
        var session = await response.Content.ReadFromJsonAsync<SessionResponse>();
        Assert.NotNull(session);
        return session;
    }

    private sealed record SessionResponse(string CsrfToken, Guid ProfileId, string Theme);
    private sealed record ThemeResponse(string Theme);
}

public sealed class TestApplication : WebApplicationFactory<Program>
{
    public const string PairCode = "synthetic-test-only-not-a-runtime-secret-12345";
    private readonly FoundationOptions options;

    public TestApplication() : this(CreateOptions()) { }
    public TestApplication(FoundationOptions options) => this.options = options;

    public static FoundationOptions CreateOptions()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../"));
        return new FoundationOptions(root, Path.Combine(root, "data/backend-tests", Guid.NewGuid().ToString("N")), PairCode);
    }

    public HttpClient Client()
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("http://127.0.0.1:5100"), HandleCookies = true });
        client.DefaultRequestHeaders.Add("Origin", "http://127.0.0.1:3000");
        return client;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<FoundationOptions>();
            services.AddSingleton(options);
            services.AddTransient<IStartupFilter, LoopbackStartupFilter>();
        });
    }

    private sealed class LoopbackStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use(async (context, following) =>
            {
                context.Connection.RemoteIpAddress = IPAddress.Loopback;
                await following(context);
            });
            next(app);
        };
    }
}
