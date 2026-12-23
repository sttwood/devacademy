using DevAcademy.Api.Logging;
using Microsoft.Extensions.Logging;
using Xunit;

namespace DevAcademy.Tests;

public sealed class LoggingTests
{
    [Fact]
    public void Should_limit_total_retained_bytes_when_many_events_are_written()
    {
        var directory = NewDirectory();
        const int fileLimit = 512;
        using var provider = new BoundedFileLoggerProvider(directory, new TestClock(), fileLimit);
        var logger = provider.CreateLogger("DevAcademy.Api");
        for (var index = 0; index < 100; index++)
        {
            logger.LogError(new EventId(50), new InvalidOperationException("private detail"), "private state");
        }
        var files = Directory.GetFiles(directory);
        Assert.Equal(2, files.Length);
        Assert.All(files, file => Assert.InRange(new FileInfo(file).Length, 1, fileLimit));
        Assert.True(provider.IsHealthy);
    }

    [Fact]
    public void Should_not_log_state_exception_message_scope_or_category_when_they_contain_secrets()
    {
        var directory = NewDirectory();
        using var provider = new BoundedFileLoggerProvider(directory, new TestClock());
        var logger = provider.CreateLogger("DevAcademy.Api.synthetic-secret");
        var formatterCalled = false;
        using var scope = logger.BeginScope("synthetic-secret-scope");
        logger.Log(LogLevel.Error, new EventId(40, "synthetic-secret-event"), "synthetic-secret-state", new InvalidOperationException("synthetic-secret-exception"), (state, error) =>
        {
            formatterCalled = true;
            return state;
        });
        var body = File.ReadAllText(Path.Combine(directory, "application.current.jsonl"));
        Assert.DoesNotContain("synthetic-secret", body);
        Assert.False(formatterCalled);
        Assert.Contains("InvalidOperationException", body);
        Assert.Contains("2026-12-23", body);
    }

    [Fact]
    public void Should_bound_records_when_incoming_state_is_oversized()
    {
        var directory = NewDirectory();
        using var provider = new BoundedFileLoggerProvider(directory, new TestClock(), 512);
        provider.CreateLogger("Other").LogError("{Body}", new string('x', 2 * 1024 * 1024));
        Assert.InRange(new FileInfo(Path.Combine(directory, "application.current.jsonl")).Length, 1, 512);
    }

    private static string NewDirectory() => Path.Combine(TestApplication.CreateOptions().DataDirectory, "logs");
}
