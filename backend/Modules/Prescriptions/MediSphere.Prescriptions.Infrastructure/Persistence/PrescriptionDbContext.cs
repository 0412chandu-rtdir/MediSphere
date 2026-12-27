using Microsoft.EntityFrameworkCore;
using MediSphere.Prescriptions.Domain.Entities;

namespace MediSphere.Prescriptions.Infrastructure.Persistence;

public class PrescriptionDbContext : DbContext
{
    public PrescriptionDbContext(DbContextOptions<PrescriptionDbContext> options) : base(options) { }

    public DbSet<Prescription>     Prescriptions => Set<Prescription>();
    public DbSet<PrescriptionItem> Items         => Set<PrescriptionItem>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasDefaultSchema("prescriptions");

        model.Entity<Prescription>(e =>
        {
            e.ToTable("Prescriptions");
            e.HasKey(x => x.Id);
            e.Property(x => x.Notes).HasMaxLength(2000);

            e.HasIndex(x => x.TenantId);
            e.HasIndex(x => new { x.TenantId, x.PatientId });

            e.HasMany(x => x.Items)
             .WithOne()
             .HasForeignKey(i => i.PrescriptionId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<PrescriptionItem>(e =>
        {
            e.ToTable("PrescriptionItems");
            e.HasKey(x => x.Id);
            e.Property(x => x.MedicationName).HasMaxLength(200).IsRequired();
            e.Property(x => x.GenericName).HasMaxLength(200).IsRequired();
            e.Property(x => x.Dosage).HasMaxLength(100).IsRequired();
            e.Property(x => x.Instructions).HasMaxLength(500);
            e.HasIndex(x => x.TenantId);
        });
    }
}
