using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MediSphere.Appointments.Infrastructure.Persistence;

public class AppointmentDbContextFactory : IDesignTimeDbContextFactory<AppointmentDbContext>
{
    public AppointmentDbContext CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<AppointmentDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=MediSphere;User Id=sa;Password=MediSphere_Dev@2024;TrustServerCertificate=True;")
            .Options;
        return new AppointmentDbContext(opts);
    }
}
