using System.Security.Cryptography;
using System.Text;

namespace DevAcademy.Api.Security;

public sealed record LocalSession(string Token, string CsrfToken, Guid ProfileId, DateTimeOffset CreatedAt)
{
    public DateTimeOffset LastSeen { get; set; } = CreatedAt;
}

public sealed class LocalSessions(TimeProvider clock, string pairingCode)
{
    public const string CookieName = "devacademy.session";
    private static readonly TimeSpan PairingLifetime = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan IdleLifetime = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan AbsoluteLifetime = TimeSpan.FromHours(8);
    private readonly object gate = new();
    private readonly DateTimeOffset pairingCreated = clock.GetUtcNow();
    private LocalSession? active;
    private bool pairingConsumed;
    private int failedAttempts;

    public bool PairingRateLimited
    {
        get { lock (gate) { return failedAttempts >= 5; } }
    }

    public LocalSession? Pair(string? code, Guid profileId)
    {
        lock (gate)
        {
            if (pairingConsumed || PairingRateLimited || clock.GetUtcNow() - pairingCreated >= PairingLifetime || !Matches(code, pairingCode))
            {
                failedAttempts++;
                return null;
            }
            pairingConsumed = true;
            active = new LocalSession(NewToken(), NewToken(), profileId, clock.GetUtcNow());
            return active;
        }
    }

    public LocalSession? Find(string? token)
    {
        lock (gate)
        {
            if (active is null || !Matches(token, active.Token))
            {
                return null;
            }
            var now = clock.GetUtcNow();
            if (now - active.CreatedAt >= AbsoluteLifetime || now - active.LastSeen >= IdleLifetime)
            {
                active = null;
                return null;
            }
            active.LastSeen = now;
            return active;
        }
    }

    public void Revoke(string token)
    {
        lock (gate)
        {
            if (active is not null && Matches(token, active.Token))
            {
                active = null;
            }
        }
    }

    public static bool Matches(string? candidate, string expected) => candidate is not null && candidate.Length == expected.Length && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(candidate), Encoding.UTF8.GetBytes(expected));
    private static string NewToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
}
