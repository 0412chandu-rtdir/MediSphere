using Microsoft.EntityFrameworkCore;
using MediSphere.Organizations.Domain.Entities;

namespace MediSphere.Organizations.Infrastructure.Persistence;

public class OrganizationDbContext : DbContext
{
    public OrganizationDbContext(DbContextOptions<OrganizationDbContext> options) : base(options) { }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<OrganizationLocation> Locations => Set<OrganizationLocation>();
    public DbSet<Department> Departments => Set<Department>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Organization>(b =>
        {
            b.ToTable("Organizations");
            b.HasKey(o => o.Id);
            b.Property(o => o.Name).HasMaxLength(200).IsRequired();
            b.Property(o => o.Slug).HasMaxLength(100).IsRequired();
            b.HasIndex(o => o.Slug).IsUnique();
            b.Property(o => o.Npi).HasMaxLength(20);
            b.Property(o => o.Phone).HasMaxLength(30);
            b.Property(o => o.Website).HasMaxLength(300);
            b.Property(o => o.Type).HasConversion<string>().HasMaxLength(50);
            b.Property(o => o.Status).HasConversion<string>().HasMaxLength(50);

            b.HasMany(o => o.Locations)
             .WithOne()
             .HasForeignKey(l => l.OrganizationId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasMany(o => o.Departments)
             .WithOne()
             .HasForeignKey(d => d.OrganizationId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<OrganizationLocation>(b =>
        {
            b.ToTable("OrganizationLocations");
            b.HasKey(l => l.Id);
            b.Property(l => l.Name).HasMaxLength(200).IsRequired();
            b.Property(l => l.Address).HasMaxLength(500).IsRequired();
            b.Property(l => l.City).HasMaxLength(100).IsRequired();
            b.Property(l => l.State).HasMaxLength(2).IsRequired();
            b.Property(l => l.ZipCode).HasMaxLength(10).IsRequired();
            b.HasIndex(l => l.OrganizationId);
        });

        builder.Entity<Department>(b =>
        {
            b.ToTable("Departments");
            b.HasKey(d => d.Id);
            b.Property(d => d.Name).HasMaxLength(200).IsRequired();
            b.Property(d => d.Code).HasMaxLength(50).IsRequired();
            b.HasIndex(d => new { d.OrganizationId, d.Code }).IsUnique();
        });
    }
}
