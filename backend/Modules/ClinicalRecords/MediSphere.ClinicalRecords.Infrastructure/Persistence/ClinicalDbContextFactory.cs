using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MediSphere.ClinicalRecords.Infrastructure.Persistence;

public class ClinicalDbContextFactory : IDesignTimeDbContextFactory<ClinicalDbContext>
{
    public ClinicalDbContext CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<ClinicalDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=MediSphere;User Id=sa;Password=MediSphere_Dev@2024;TrustServerCertificate=True;")
            .Options;
        return new ClinicalDbContext(opts);
    }
}
