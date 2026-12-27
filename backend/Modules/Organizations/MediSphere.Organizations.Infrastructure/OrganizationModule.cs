using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediSphere.Organizations.Infrastructure.Persistence;

namespace MediSphere.Organizations.Infrastructure;

public static class OrganizationModule
{
    public static IServiceCollection AddOrganizationModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")!;

        services.AddDbContext<OrganizationDbContext>(opts =>
            opts.UseSqlServer(connectionString));

        return services;
    }
}
