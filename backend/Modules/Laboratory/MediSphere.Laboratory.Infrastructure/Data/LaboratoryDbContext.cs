using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MediSphere.Laboratory.Domain.Entities;

namespace MediSphere.Laboratory.Infrastructure.Data;

public class LaboratoryDbContext : DbContext
{
    public LaboratoryDbContext(DbContextOptions<LaboratoryDbContext> options) : base(options) { }

    public DbSet<LabTestCatalog> LabTestCatalog => Set<LabTestCatalog>();
    public DbSet<LabOrder>       LabOrders      => Set<LabOrder>();
    public DbSet<LabOrderItem>   LabOrderItems  => Set<LabOrderItem>();
    public DbSet<LabResult>      LabResults     => Set<LabResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("laboratory");

        modelBuilder.Entity<LabTestCatalog>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Price).HasColumnType("decimal(10,2)");
            e.Property(x => x.ReferenceMin).HasColumnType("decimal(10,4)");
            e.Property(x => x.ReferenceMax).HasColumnType("decimal(10,4)");
        });

        modelBuilder.Entity<LabOrder>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.OrderNumber).IsUnique();
            e.HasIndex(x => new { x.TenantId, x.PatientId });
            e.HasIndex(x => new { x.TenantId, x.Status });
            e.HasMany(x => x.Items).WithOne().HasForeignKey(i => i.LabOrderId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LabOrderItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Price).HasColumnType("decimal(10,2)");
            e.HasOne(x => x.Result).WithOne().HasForeignKey<LabResult>(r => r.LabOrderItemId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LabResult>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.NumericValue).HasColumnType("decimal(14,4)");
        });
    }
}

public class LaboratoryDbContextFactory : IDesignTimeDbContextFactory<LaboratoryDbContext>
{
    public LaboratoryDbContext CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<LaboratoryDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=MediSphere;User Id=sa;Password=MediSphere_Dev@2024;TrustServerCertificate=True")
            .Options;
        return new LaboratoryDbContext(opts);
    }
}
