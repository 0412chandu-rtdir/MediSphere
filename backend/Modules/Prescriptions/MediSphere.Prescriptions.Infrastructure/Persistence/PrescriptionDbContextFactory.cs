using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MediSphere.Prescriptions.Infrastructure.Persistence;

public class PrescriptionDbContextFactory : IDesignTimeDbContextFactory<PrescriptionDbContext>
{
    public PrescriptionDbContext CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<PrescriptionDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=MediSphere;User Id=sa;Password=MediSphere_Dev@2024;TrustServerCertificate=True;")
            .Options;
        return new PrescriptionDbContext(opts);
    }
}
