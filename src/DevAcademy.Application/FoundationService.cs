using DevAcademy.Domain;

namespace DevAcademy.Application;

public interface IProfileRepository
{
    Task<Guid> GetLocalProfileIdAsync(CancellationToken cancellationToken);
    Task<string?> GetThemeAsync(Guid ownerId, CancellationToken cancellationToken);
    Task<bool> SaveThemeAsync(Guid ownerId, string theme, CancellationToken cancellationToken);
}

public sealed class FoundationService(IProfileRepository profiles)
{
    public Task<Guid> GetLocalProfileIdAsync(CancellationToken cancellationToken) => profiles.GetLocalProfileIdAsync(cancellationToken);
    public Task<string?> GetThemeAsync(Guid ownerId, CancellationToken cancellationToken) => profiles.GetThemeAsync(ownerId, cancellationToken);

    public Task<bool> SaveThemeAsync(Guid ownerId, string? theme, CancellationToken cancellationToken)
    {
        if (!ThemePreference.IsValid(theme))
        {
            throw new ArgumentException("Theme must be light, dark or system.", nameof(theme));
        }
        return profiles.SaveThemeAsync(ownerId, theme ?? ThemePreference.Default, cancellationToken);
    }
}
