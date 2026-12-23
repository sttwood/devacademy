using System.Text;
using System.Text.Json;

namespace DevAcademy.Api.Logging;

public sealed class BoundedFileLoggerProvider : ILoggerProvider
{
    public const int DefaultMaximumBytes = 1024 * 1024;
    private readonly string currentPath;
    private readonly string previousPath;
    private readonly int maximumBytes;
    private readonly TimeProvider clock;
    private readonly Func<string?>? getTraceId;
    private readonly object gate = new();
    private bool healthy = true;
    private bool disposed;

    public BoundedFileLoggerProvider(string directory, TimeProvider clock, int maximumBytes = DefaultMaximumBytes, Func<string?>? getTraceId = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maximumBytes, 256);
        if (new DirectoryInfo(directory).LinkTarget is not null)
        {
            throw new InvalidOperationException("Logging directory cannot be a reparse point.");
        }
        Directory.CreateDirectory(directory);
        currentPath = Path.Combine(directory, "application.current.jsonl");
        previousPath = Path.Combine(directory, "application.previous.jsonl");
        this.maximumBytes = maximumBytes;
        this.clock = clock;
        this.getTraceId = getTraceId;
        ValidateRegularFile(currentPath);
        ValidateRegularFile(previousPath);
        if (new FileInfo(previousPath) is { Exists: true } previous && previous.Length > maximumBytes)
        {
            throw new InvalidOperationException("Existing log exceeds the configured retention limit.");
        }
        if (new FileInfo(currentPath) is { Exists: true } current && current.Length > maximumBytes)
        {
            throw new InvalidOperationException("Existing log exceeds the configured retention limit.");
        }
        Write("application", LogLevel.Information, new EventId(0), null);
    }

    public bool IsHealthy
    {
        get { lock (gate) { return healthy; } }
    }

    public ILogger CreateLogger(string categoryName) => new MetadataLogger(this, categoryName.StartsWith("DevAcademy", StringComparison.Ordinal) ? "application" : "framework");

    public void Dispose()
    {
        lock (gate) { disposed = true; }
    }

    private void Write(string component, LogLevel level, EventId eventId, Exception? exception)
    {
        lock (gate)
        {
            if (disposed || !healthy)
            {
                return;
            }
            // Never format state/scopes/exception messages: they may contain source, secrets or personal data.
            var candidateTrace = getTraceId?.Invoke();
            var traceId = candidateTrace is { Length: 32 } && candidateTrace.All(Uri.IsHexDigit) ? candidateTrace : null;
            var line = JsonSerializer.Serialize(new { atUtc = clock.GetUtcNow(), component, level = level.ToString(), eventId = eventId.Id, traceId, errorType = SafeErrorType(exception) }) + "\n";
            var bytes = Encoding.UTF8.GetBytes(line);
            try
            {
                ValidateRegularFile(currentPath);
                ValidateRegularFile(previousPath);
                if (File.Exists(currentPath) && new FileInfo(currentPath).Length + bytes.Length > maximumBytes)
                {
                    File.Move(currentPath, previousPath, overwrite: true);
                }
                using var stream = new FileStream(currentPath, FileMode.Append, FileAccess.Write, FileShare.Read);
                stream.Write(bytes);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                healthy = false;
                // One bounded fallback notice per process; readiness reports the failure rather than hiding it.
                Console.Error.WriteLine("Local logging failed. Check the application data directory.");
            }
        }
    }

    private static void ValidateRegularFile(string path)
    {
        var file = new FileInfo(path);
        if (file.LinkTarget is not null || (file.Exists && file.Attributes.HasFlag(FileAttributes.ReparsePoint)))
        {
            throw new IOException("Logging files cannot be reparse points.");
        }
    }

    private static string? SafeErrorType(Exception? exception) => exception?.GetType().Name switch
    {
        null => null,
        "ArgumentException" => "ArgumentException",
        "InvalidOperationException" => "InvalidOperationException",
        "SqliteException" => "SqliteException",
        "IOException" => "IOException",
        "UnauthorizedAccessException" => "UnauthorizedAccessException",
        "BadHttpRequestException" => "BadHttpRequestException",
        _ => "Other"
    };

    private sealed class MetadataLogger(BoundedFileLoggerProvider provider, string component) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel))
            {
                provider.Write(component, logLevel, eventId, exception);
            }
        }
    }
}
