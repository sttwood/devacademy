using DevAcademy.Domain;
using Microsoft.EntityFrameworkCore;

namespace DevAcademy.Infrastructure;

public sealed class AcademyDbContext(DbContextOptions<AcademyDbContext> options) : DbContext(options)
{
    public DbSet<LearnerProfile> LearnerProfiles => Set<LearnerProfile>();
    public DbSet<UserSetting> UserSettings => Set<UserSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LearnerProfile>().HasKey(profile => profile.Id);
        modelBuilder.Entity<UserSetting>().HasKey(setting => new { setting.LearnerProfileId, setting.Key });
        modelBuilder.Entity<UserSetting>().Property(setting => setting.Key).HasMaxLength(40);
        modelBuilder.Entity<UserSetting>().Property(setting => setting.Value).HasMaxLength(20);
        modelBuilder.Entity<UserSetting>().HasOne<LearnerProfile>().WithMany().HasForeignKey(setting => setting.LearnerProfileId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<UserSetting>().ToTable("UserSettings", table => table.HasCheckConstraint("CK_UserSettings_Theme", "\"Key\" = 'theme' AND \"Value\" IN ('light', 'dark', 'system')"));
    }
}
