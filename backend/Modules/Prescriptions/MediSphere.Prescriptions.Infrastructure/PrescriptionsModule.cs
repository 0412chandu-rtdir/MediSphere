using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediSphere.Prescriptions.Application.Services;
using MediSphere.Prescriptions.Infrastructure.Persistence;
using MediSphere.Prescriptions.Infrastructure.Services;

namespace MediSphere.Prescriptions.Infrastructure;

public static class PrescriptionsModule
{
    public static IServiceCollection AddPrescriptionsModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is required.");

        services.AddDbContext<PrescriptionDbContext>(opts =>
            opts.UseSqlServer(cs, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "prescriptions")));

        services.AddScoped<IPrescriptionService, PrescriptionService>();

        return services;
    }
}
