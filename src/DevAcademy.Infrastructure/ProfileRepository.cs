using DevAcademy.Application;
using Microsoft.EntityFrameworkCore;

namespace DevAcademy.Infrastructure;

public sealed class ProfileRepository(AcademyDbContext database) : IProfileRepository
{
    public Task<Guid> GetLocalProfileIdAsync(CancellationToken cancellationToken) => database.LearnerProfiles.Select(profile => profile.Id).SingleAsync(cancellationToken);

    public Task<string?> GetThemeAsync(Guid ownerId, CancellationToken cancellationToken) => database.UserSettings.Where(setting => setting.LearnerProfileId == ownerId && setting.Key == "theme").Select(setting => setting.Value).SingleOrDefaultAsync(cancellationToken);

    public async Task<bool> SaveThemeAsync(Guid ownerId, string theme, CancellationToken cancellationToken)
    {
        var setting = await database.UserSettings.SingleOrDefaultAsync(setting => setting.LearnerProfileId == ownerId && setting.Key == "theme", cancellationToken);
        if (setting is null)
        {
            return false;
        }
        setting.Value = theme;
        await database.SaveChangesAsync(cancellationToken);
        return true;
    }
}
