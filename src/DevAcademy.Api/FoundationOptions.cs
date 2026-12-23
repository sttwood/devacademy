namespace DevAcademy.Api;

public sealed record FoundationOptions(string WorkspaceRoot, string DataDirectory, string PairingCode)
{
    public const string Origin = "http://127.0.0.1:3000";
    public const string Authority = "127.0.0.1:5100";

    public static FoundationOptions FromConfiguration(IConfiguration configuration, string contentRoot)
    {
        var root = FindWorkspaceRoot(contentRoot);
        var relativeDirectory = configuration["DEVACADEMY_DATA_DIRECTORY"] ?? "data/application";
        var code = configuration["DEVACADEMY_PAIRING_CODE"];
        if (string.IsNullOrWhiteSpace(code) || code.Length < 16 || code.Length > 128)
        {
            throw new InvalidOperationException("A per-launch DEVACADEMY_PAIRING_CODE of 16 to 128 characters is required.");
        }
        if (Path.IsPathRooted(relativeDirectory))
        {
            throw new InvalidOperationException("Data directory must be relative to the repository data root.");
        }
        var directory = Path.GetFullPath(Path.Combine(root, relativeDirectory));
        var options = new FoundationOptions(root, directory, code);
        options.ValidateDataBoundary();
        return options;
    }

    private static string FindWorkspaceRoot(string contentRoot)
    {
        for (var directory = new DirectoryInfo(contentRoot); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(Path.Combine(directory.FullName, ".node-version")))
            {
                return directory.FullName;
            }
        }
        throw new InvalidOperationException("Start the application inside the pinned DevAcademy workspace.");
    }

    public void ValidateDataBoundary()
    {
        var root = Path.GetFullPath(WorkspaceRoot);
        var directory = Path.GetFullPath(DataDirectory);
        var dataRoot = Path.Combine(root, "data") + Path.DirectorySeparatorChar;
        if (!directory.StartsWith(dataRoot, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Data directory must remain inside the repository data root.");
        }
        for (var candidate = new DirectoryInfo(directory); candidate is not null; candidate = candidate.Parent)
        {
            if (candidate.LinkTarget is not null || (candidate.Exists && candidate.Attributes.HasFlag(FileAttributes.ReparsePoint)))
            {
                throw new InvalidOperationException("Reparse points are not permitted in the application data path.");
            }
            if (string.Equals(candidate.FullName, root, StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
        }
        var database = Path.Combine(directory, "devacademy.db");
        if (new FileInfo(database).LinkTarget is not null || (File.Exists(database) && File.GetAttributes(database).HasFlag(FileAttributes.ReparsePoint)))
        {
            throw new InvalidOperationException("Database path cannot be a reparse point.");
        }
    }
}
