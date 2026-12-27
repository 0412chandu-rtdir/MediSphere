using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MediSphere.Patients.Infrastructure.Persistence;

/// <summary>Used by EF Core tools (migrations) at design time only.</summary>
public class PatientDbContextFactory : IDesignTimeDbContextFactory<PatientDbContext>
{
    public PatientDbContext CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<PatientDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=MediSphere;User Id=sa;Password=MediSphere_Dev@2024;TrustServerCertificate=True;")
            .Options;
        return new PatientDbContext(opts);
    }
}
