using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MediSphere.Billing.Domain.Entities;

namespace MediSphere.Billing.Infrastructure.Data;

public class BillingDbContext : DbContext
{
    public BillingDbContext(DbContextOptions<BillingDbContext> options) : base(options) { }

    public DbSet<Invoice>         Invoices         => Set<Invoice>();
    public DbSet<InvoiceItem>     InvoiceItems     => Set<InvoiceItem>();
    public DbSet<Payment>         Payments         => Set<Payment>();
    public DbSet<InsurancePolicy> InsurancePolicies => Set<InsurancePolicy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("billing");

        modelBuilder.Entity<Invoice>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.InvoiceNumber).IsUnique();
            e.HasIndex(x => new { x.TenantId, x.PatientId });
            e.HasIndex(x => new { x.TenantId, x.Status });
            e.Property(x => x.SubTotal).HasColumnType("decimal(12,2)");
            e.Property(x => x.TaxAmount).HasColumnType("decimal(12,2)");
            e.Property(x => x.DiscountAmount).HasColumnType("decimal(12,2)");
            e.Property(x => x.TotalAmount).HasColumnType("decimal(12,2)");
            e.Property(x => x.PaidAmount).HasColumnType("decimal(12,2)");
            e.Ignore(x => x.BalanceDue);    // computed property

            e.HasMany(x => x.Items)
             .WithOne().HasForeignKey(i => i.InvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Payments)
             .WithOne().HasForeignKey(p => p.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InvoiceItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UnitPrice).HasColumnType("decimal(12,2)");
            e.Ignore(x => x.LineTotal);    // computed property
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Amount).HasColumnType("decimal(12,2)");
        });

        modelBuilder.Entity<InsurancePolicy>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.TenantId, x.PatientId });
        });
    }
}

public class BillingDbContextFactory : IDesignTimeDbContextFactory<BillingDbContext>
{
    public BillingDbContext CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<BillingDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=MediSphere;User Id=sa;Password=MediSphere_Dev@2024;TrustServerCertificate=True")
            .Options;
        return new BillingDbContext(opts);
    }
}
