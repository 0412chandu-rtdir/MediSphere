using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediSphere.ClinicalRecords.Application.Services;
using MediSphere.ClinicalRecords.Infrastructure.Persistence;
using MediSphere.ClinicalRecords.Infrastructure.Services;

namespace MediSphere.ClinicalRecords.Infrastructure;

public static class ClinicalRecordsModule
{
    public static IServiceCollection AddClinicalRecordsModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is required.");

        services.AddDbContext<ClinicalDbContext>(opts =>
            opts.UseSqlServer(cs, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "clinical")));

        services.AddScoped<IEncounterService, EncounterService>();

        return services;
    }
}
