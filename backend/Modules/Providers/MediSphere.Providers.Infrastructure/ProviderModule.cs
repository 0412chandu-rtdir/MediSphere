using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediSphere.Providers.Application.Services;
using MediSphere.Providers.Infrastructure.Persistence;
using MediSphere.Providers.Infrastructure.Services;

namespace MediSphere.Providers.Infrastructure;

public static class ProviderModule
{
    public static IServiceCollection AddProviderModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is required.");

        services.AddDbContext<ProviderDbContext>(opts =>
            opts.UseSqlServer(cs, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "providers")));

        services.AddScoped<IProviderService, ProviderService>();

        return services;
    }
}
