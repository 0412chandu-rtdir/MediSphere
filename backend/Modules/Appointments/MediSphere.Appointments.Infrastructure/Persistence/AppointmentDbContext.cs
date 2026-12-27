using Microsoft.EntityFrameworkCore;
using MediSphere.Appointments.Domain.Entities;

namespace MediSphere.Appointments.Infrastructure.Persistence;

public class AppointmentDbContext : DbContext
{
    public AppointmentDbContext(DbContextOptions<AppointmentDbContext> options) : base(options) { }

    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasDefaultSchema("appointments");

        model.Entity<Appointment>(e =>
        {
            e.ToTable("Appointments");
            e.HasKey(a => a.Id);
            e.Property(a => a.ChiefComplaint).HasMaxLength(500);
            e.Property(a => a.Notes).HasMaxLength(2000);
            e.Property(a => a.CancellationNote).HasMaxLength(500);

            // Concurrency token -- prevents double-booking at DB level
            e.Property(a => a.RowVersion).IsRowVersion();

            e.HasIndex(a => a.TenantId);
            e.HasIndex(a => new { a.TenantId, a.PatientId });
            e.HasIndex(a => new { a.TenantId, a.ProviderId });

            // Prevent two appointments for same provider overlapping
            // (enforced in service + this index speeds the overlap query)
            e.HasIndex(a => new { a.ProviderId, a.ScheduledStart, a.ScheduledEnd });
        });
    }
}
