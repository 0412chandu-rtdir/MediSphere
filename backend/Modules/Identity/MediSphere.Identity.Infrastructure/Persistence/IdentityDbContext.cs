using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MediSphere.Identity.Infrastructure.Entities;

namespace MediSphere.Identity.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext for Identity module.
/// Inherits IdentityDbContext to get all ASP.NET Core Identity tables.
/// </summary>
public class IdentityDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options) { }

    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Rename Identity tables to match our naming convention
        builder.Entity<ApplicationUser>().ToTable("Users");
        builder.Entity<ApplicationRole>().ToTable("Roles");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");

        builder.Entity<ApplicationUser>(b =>
        {
            b.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
            b.Property(u => u.LastName).HasMaxLength(100).IsRequired();
        });

        builder.Entity<ApplicationRole>(b =>
        {
            b.Property(r => r.Description).HasMaxLength(500);
        });

        builder.Entity<Membership>(b =>
        {
            b.ToTable("Memberships");
            b.HasKey(m => m.Id);
            b.Property(m => m.RoleName).HasMaxLength(100).IsRequired();
            b.Property(m => m.InvitationToken).HasMaxLength(500);

            // A user can only have one active membership per org per role
            b.HasIndex(m => new { m.UserId, m.OrganizationId, m.RoleName }).IsUnique();
            b.HasIndex(m => m.OrganizationId);
            b.HasIndex(m => m.InvitationToken);

            b.HasOne(m => m.User)
             .WithMany(u => u.Memberships)
             .HasForeignKey(m => m.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<RefreshToken>(b =>
        {
            b.ToTable("RefreshTokens");
            b.HasKey(r => r.Id);
            b.Property(r => r.Token).HasMaxLength(500).IsRequired();
            b.HasIndex(r => r.Token).IsUnique();
            b.HasIndex(r => r.UserId);
            b.HasOne(r => r.User)
             .WithMany()
             .HasForeignKey(r => r.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed roles
        SeedRoles(builder);
    }

    private static void SeedRoles(ModelBuilder builder)
    {
        var roles = new[]
        {
            new ApplicationRole("SuperAdmin",    MediSphere.Identity.Domain.Enums.RoleScope.Platform)      { Id = new Guid("00000000-0000-0000-0001-000000000001") },
            new ApplicationRole("OrgAdmin",      MediSphere.Identity.Domain.Enums.RoleScope.Organization)  { Id = new Guid("00000000-0000-0000-0001-000000000002") },
            new ApplicationRole("Doctor",        MediSphere.Identity.Domain.Enums.RoleScope.Organization)  { Id = new Guid("00000000-0000-0000-0001-000000000003") },
            new ApplicationRole("Nurse",         MediSphere.Identity.Domain.Enums.RoleScope.Organization)  { Id = new Guid("00000000-0000-0000-0001-000000000004") },
            new ApplicationRole("Receptionist",  MediSphere.Identity.Domain.Enums.RoleScope.Organization)  { Id = new Guid("00000000-0000-0000-0001-000000000005") },
            new ApplicationRole("BillingStaff",  MediSphere.Identity.Domain.Enums.RoleScope.Organization)  { Id = new Guid("00000000-0000-0000-0001-000000000006") },
            new ApplicationRole("LabTechnician", MediSphere.Identity.Domain.Enums.RoleScope.Organization)  { Id = new Guid("00000000-0000-0000-0001-000000000007") },
            new ApplicationRole("Pharmacist",    MediSphere.Identity.Domain.Enums.RoleScope.Organization)  { Id = new Guid("00000000-0000-0000-0001-000000000008") },
            new ApplicationRole("Patient",       MediSphere.Identity.Domain.Enums.RoleScope.Patient)       { Id = new Guid("00000000-0000-0000-0001-000000000009") },
        };
        builder.Entity<ApplicationRole>().HasData(roles);
    }
}
