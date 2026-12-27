using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediSphere.Patients.Application.Services;
using MediSphere.Patients.Infrastructure.Persistence;
using MediSphere.Patients.Infrastructure.Services;

namespace MediSphere.Patients.Infrastructure;

public static class PatientModule
{
    public static IServiceCollection AddPatientModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is required.");

        services.AddDbContext<PatientDbContext>(opts =>
            opts.UseSqlServer(cs, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "patients")));

        services.AddScoped<IPatientService, PatientService>();

        return services;
    }
}
