using Microsoft.EntityFrameworkCore;
using MediSphere.Providers.Domain.Entities;

namespace MediSphere.Providers.Infrastructure.Persistence;

public class ProviderDbContext : DbContext
{
    public ProviderDbContext(DbContextOptions<ProviderDbContext> options) : base(options) { }

    public DbSet<Provider>         Providers  => Set<Provider>();
    public DbSet<ProviderSchedule> Schedules  => Set<ProviderSchedule>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasDefaultSchema("providers");

        model.Entity<Provider>(e =>
        {
            e.ToTable("Providers");
            e.HasKey(p => p.Id);
            e.Property(p => p.FirstName).HasMaxLength(100).IsRequired();
            e.Property(p => p.LastName).HasMaxLength(100).IsRequired();
            e.Property(p => p.MiddleName).HasMaxLength(100);
            e.Property(p => p.Npi).HasMaxLength(10);
            e.Property(p => p.LicenseNumber).HasMaxLength(50);
            e.Property(p => p.Specialization).HasMaxLength(200);
            e.Property(p => p.SubSpecialization).HasMaxLength(200);
            e.Property(p => p.Bio).HasMaxLength(2000);

            e.HasIndex(p => p.TenantId);
            e.HasIndex(p => new { p.TenantId, p.UserId }).IsUnique();

            e.HasMany(p => p.Schedules)
             .WithOne()
             .HasForeignKey(s => s.ProviderId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<ProviderSchedule>(e =>
        {
            e.ToTable("ProviderSchedules");
            e.HasKey(s => s.Id);
            e.HasIndex(s => new { s.ProviderId, s.DayOfWeek });
        });
    }
}
