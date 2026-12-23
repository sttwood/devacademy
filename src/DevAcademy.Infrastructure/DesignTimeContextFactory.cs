using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DevAcademy.Infrastructure;

public sealed class DesignTimeContextFactory : IDesignTimeDbContextFactory<AcademyDbContext>
{
    public AcademyDbContext CreateDbContext(string[] args)
    {
        // Migration generation needs model metadata only; no database is initialized here.
        var connection = new SqliteConnectionStringBuilder { DataSource = ":memory:", ForeignKeys = true };
        return new AcademyDbContext(new DbContextOptionsBuilder<AcademyDbContext>().UseSqlite(connection.ToString()).Options);
    }
}
