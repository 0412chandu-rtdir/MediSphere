using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MediSphere.Providers.Infrastructure.Persistence;

public class ProviderDbContextFactory : IDesignTimeDbContextFactory<ProviderDbContext>
{
    public ProviderDbContext CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<ProviderDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=MediSphere;User Id=sa;Password=MediSphere_Dev@2024;TrustServerCertificate=True;")
            .Options;
        return new ProviderDbContext(opts);
    }
}
