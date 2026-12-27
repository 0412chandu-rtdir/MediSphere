using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediSphere.Appointments.Application.Services;
using MediSphere.Appointments.Infrastructure.Persistence;
using MediSphere.Appointments.Infrastructure.Services;

namespace MediSphere.Appointments.Infrastructure;

public static class AppointmentModule
{
    public static IServiceCollection AddAppointmentModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is required.");

        services.AddDbContext<AppointmentDbContext>(opts =>
            opts.UseSqlServer(cs, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "appointments")));

        services.AddScoped<IAppointmentService, AppointmentService>();

        return services;
    }
}
