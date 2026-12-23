using DevAcademy.Api.Security;
using Xunit;

namespace DevAcademy.Tests;

public sealed class SessionTests
{
    [Fact]
    public void Should_consume_pairing_code_when_valid_code_is_used_once()
    {
        var clock = new TestClock();
        var sessions = new LocalSessions(clock, "synthetic-test-pairing-code-with-32-characters");
        Assert.NotNull(sessions.Pair("synthetic-test-pairing-code-with-32-characters", Guid.NewGuid()));
        Assert.Null(sessions.Pair("synthetic-test-pairing-code-with-32-characters", Guid.NewGuid()));
    }

    [Fact]
    public void Should_reject_pairing_when_code_expired()
    {
        var clock = new TestClock();
        var sessions = new LocalSessions(clock, "synthetic-test-pairing-code-with-32-characters");
        clock.Advance(TimeSpan.FromMinutes(5));
        Assert.Null(sessions.Pair("synthetic-test-pairing-code-with-32-characters", Guid.NewGuid()));
    }

    [Fact]
    public void Should_expire_session_when_idle_limit_is_reached()
    {
        var clock = new TestClock();
        var sessions = new LocalSessions(clock, "synthetic-test-pairing-code-with-32-characters");
        var session = sessions.Pair("synthetic-test-pairing-code-with-32-characters", Guid.NewGuid());
        Assert.NotNull(session);
        clock.Advance(TimeSpan.FromMinutes(30));
        Assert.Null(sessions.Find(session.Token));
    }

    [Fact]
    public void Should_expire_session_when_absolute_limit_is_reached_despite_activity()
    {
        var clock = new TestClock();
        var sessions = new LocalSessions(clock, "synthetic-test-pairing-code-with-32-characters");
        var session = sessions.Pair("synthetic-test-pairing-code-with-32-characters", Guid.NewGuid());
        Assert.NotNull(session);
        for (var step = 0; step < 23; step++)
        {
            clock.Advance(TimeSpan.FromMinutes(20));
            Assert.NotNull(sessions.Find(session.Token));
        }
        clock.Advance(TimeSpan.FromMinutes(20));
        Assert.Null(sessions.Find(session.Token));
    }
}

public sealed class TestClock : TimeProvider
{
    private DateTimeOffset current = new(2026, 12, 23, 0, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => current;
    public void Advance(TimeSpan duration) => current += duration;
}
