using Microsoft.EntityFrameworkCore;
using MediSphere.ClinicalRecords.Domain.Entities;

namespace MediSphere.ClinicalRecords.Infrastructure.Persistence;

public class ClinicalDbContext : DbContext
{
    public ClinicalDbContext(DbContextOptions<ClinicalDbContext> options) : base(options) { }

    public DbSet<Encounter>         Encounters      => Set<Encounter>();
    public DbSet<VitalObservation>  Vitals          => Set<VitalObservation>();
    public DbSet<Diagnosis>         Diagnoses       => Set<Diagnosis>();
    public DbSet<ClinicalNote>      Notes           => Set<ClinicalNote>();
    public DbSet<TreatmentPlan>     TreatmentPlans  => Set<TreatmentPlan>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasDefaultSchema("clinical");

        model.Entity<Encounter>(e =>
        {
            e.ToTable("Encounters");
            e.HasKey(x => x.Id);
            e.Property(x => x.ChiefComplaint).HasMaxLength(500);
            e.Property(x => x.HistoryOfPresentIllness).HasMaxLength(4000);
            e.Property(x => x.ReviewOfSystems).HasMaxLength(4000);
            e.Property(x => x.PhysicalExamination).HasMaxLength(4000);
            e.Property(x => x.Assessment).HasMaxLength(4000);
            e.Property(x => x.Plan).HasMaxLength(4000);

            e.HasIndex(x => x.TenantId);
            e.HasIndex(x => new { x.TenantId, x.PatientId });
            e.HasIndex(x => new { x.TenantId, x.ProviderId });

            e.HasMany(x => x.Vitals)
             .WithOne().HasForeignKey(v => v.EncounterId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Diagnoses)
             .WithOne().HasForeignKey(d => d.EncounterId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Notes)
             .WithOne().HasForeignKey(n => n.EncounterId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.TreatmentPlans)
             .WithOne().HasForeignKey(t => t.EncounterId).OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<VitalObservation>(e =>
        {
            e.ToTable("VitalObservations");
            e.HasKey(x => x.Id);
            e.Property(x => x.Unit).HasMaxLength(20).IsRequired();
            e.Property(x => x.Value).HasPrecision(10, 4);
        });

        model.Entity<Diagnosis>(e =>
        {
            e.ToTable("Diagnoses");
            e.HasKey(x => x.Id);
            e.Property(x => x.Icd10Code).HasMaxLength(10).IsRequired();
            e.Property(x => x.Description).HasMaxLength(500).IsRequired();
            e.Property(x => x.Notes).HasMaxLength(1000);
        });

        model.Entity<ClinicalNote>(e =>
        {
            e.ToTable("ClinicalNotes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Content).HasMaxLength(10000).IsRequired();
        });

        model.Entity<TreatmentPlan>(e =>
        {
            e.ToTable("TreatmentPlans");
            e.HasKey(x => x.Id);
            e.Property(x => x.Description).HasMaxLength(4000).IsRequired();
        });
    }
}
