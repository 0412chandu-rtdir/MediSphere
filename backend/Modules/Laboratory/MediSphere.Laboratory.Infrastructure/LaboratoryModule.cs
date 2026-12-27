using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediSphere.Laboratory.Application.Services;
using MediSphere.Laboratory.Infrastructure.Data;
using MediSphere.Laboratory.Infrastructure.Services;

namespace MediSphere.Laboratory.Infrastructure;

public static class LaboratoryModule
{
    public static IServiceCollection AddLaboratoryModule(
        this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<LaboratoryDbContext>(opts =>
            opts.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        services.AddScoped<ILabService, LabService>();
        return services;
    }

    public static async Task MigrateLaboratoryAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaboratoryDbContext>();
        await db.Database.MigrateAsync();
    }
}
