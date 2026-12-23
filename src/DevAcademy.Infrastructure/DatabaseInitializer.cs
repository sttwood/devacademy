using DevAcademy.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DevAcademy.Infrastructure;

public sealed class DatabaseInitializer(AcademyDbContext database)
{
    private static readonly Guid LocalProfileId = new("a8d4dbb6-40c4-4d59-8b13-2eb639ebf4bf");

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        var connection = database.Database.GetDbConnection();
        if (!File.Exists(connection.DataSource))
        {
            var creation = new SqliteConnectionStringBuilder(connection.ConnectionString) { Mode = SqliteOpenMode.ReadWriteCreate };
            await using var initialConnection = new SqliteConnection(creation.ToString());
            await initialConnection.OpenAsync(cancellationToken);
        }
        await connection.OpenAsync(cancellationToken);
        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%'";
            var tables = new List<string>();
            await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    tables.Add(reader.GetString(0));
                }
            }
            if (tables.Count > 0 && !tables.Contains("__EFMigrationsHistory", StringComparer.Ordinal))
            {
                throw new InvalidOperationException("Existing database has an unknown schema. Initialization was refused.");
            }
            var knownMigrations = database.Database.GetMigrations().ToHashSet(StringComparer.Ordinal);
            var appliedMigrations = await database.Database.GetAppliedMigrationsAsync(cancellationToken);
            if (appliedMigrations.Any(migration => !knownMigrations.Contains(migration)))
            {
                throw new InvalidOperationException("Database schema is newer or incompatible. Initialization was refused.");
            }
        }
        finally
        {
            await connection.CloseAsync();
        }
        await database.Database.MigrateAsync(cancellationToken);
        if (!await database.LearnerProfiles.AnyAsync(cancellationToken))
        {
            var profile = new LearnerProfile { Id = LocalProfileId };
            database.LearnerProfiles.Add(profile);
            database.UserSettings.Add(new UserSetting { LearnerProfileId = profile.Id });
            await database.SaveChangesAsync(cancellationToken);
        }
    }
}
