using Microsoft.EntityFrameworkCore;
using MediSphere.Patients.Domain.Entities;

namespace MediSphere.Patients.Infrastructure.Persistence;

public class PatientDbContext : DbContext
{
    public PatientDbContext(DbContextOptions<PatientDbContext> options) : base(options) { }

    public DbSet<Patient>           Patients           => Set<Patient>();
    public DbSet<PatientAllergy>    PatientAllergies   => Set<PatientAllergy>();
    public DbSet<PatientContact>    PatientContacts    => Set<PatientContact>();
    public DbSet<PatientIdentifier> PatientIdentifiers => Set<PatientIdentifier>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasDefaultSchema("patients");

        // ── Patient ──────────────────────────────────────────────────────────
        model.Entity<Patient>(e =>
        {
            e.ToTable("Patients");
            e.HasKey(p => p.Id);
            e.Property(p => p.FirstName).HasMaxLength(100).IsRequired();
            e.Property(p => p.LastName).HasMaxLength(100).IsRequired();
            e.Property(p => p.MiddleName).HasMaxLength(100);
            e.Property(p => p.Mrn).HasMaxLength(20).IsRequired();
            e.Property(p => p.Email).HasMaxLength(256);
            e.Property(p => p.Phone).HasMaxLength(20);
            e.Property(p => p.AddressLine1).HasMaxLength(200);
            e.Property(p => p.AddressLine2).HasMaxLength(200);
            e.Property(p => p.City).HasMaxLength(100);
            e.Property(p => p.State).HasMaxLength(50);
            e.Property(p => p.ZipCode).HasMaxLength(10);

            // Tenant-unique MRN
            e.HasIndex(p => new { p.TenantId, p.Mrn }).IsUnique();
            e.HasIndex(p => new { p.TenantId, p.LastName, p.FirstName });
            e.HasIndex(p => p.TenantId);

            e.HasMany(p => p.Allergies)
             .WithOne()
             .HasForeignKey(a => a.PatientId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(p => p.Contacts)
             .WithOne()
             .HasForeignKey(c => c.PatientId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(p => p.Identifiers)
             .WithOne()
             .HasForeignKey(i => i.PatientId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<PatientAllergy>(e =>
        {
            e.ToTable("PatientAllergies");
            e.HasKey(a => a.Id);
            e.Property(a => a.Substance).HasMaxLength(200).IsRequired();
            e.Property(a => a.Reaction).HasMaxLength(500);
            e.HasIndex(a => a.TenantId);
        });

        model.Entity<PatientContact>(e =>
        {
            e.ToTable("PatientContacts");
            e.HasKey(c => c.Id);
            e.Property(c => c.Name).HasMaxLength(200).IsRequired();
            e.Property(c => c.Phone).HasMaxLength(20);
            e.Property(c => c.Email).HasMaxLength(256);
        });

        model.Entity<PatientIdentifier>(e =>
        {
            e.ToTable("PatientIdentifiers");
            e.HasKey(i => i.Id);
            e.Property(i => i.System).HasMaxLength(50).IsRequired();
            e.Property(i => i.Value).HasMaxLength(100).IsRequired();
            // Unique per system per tenant
            e.HasIndex(i => new { i.TenantId, i.System, i.Value }).IsUnique();
        });
    }
}
