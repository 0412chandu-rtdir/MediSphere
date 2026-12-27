using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediSphere.Billing.Application.Services;
using MediSphere.Billing.Infrastructure.Data;
using MediSphere.Billing.Infrastructure.Services;

namespace MediSphere.Billing.Infrastructure;

public static class BillingModule
{
    public static IServiceCollection AddBillingModule(
        this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<BillingDbContext>(opts =>
            opts.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        services.AddScoped<IBillingService, BillingService>();
        return services;
    }

    public static async Task MigrateBillingAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BillingDbContext>();
        await db.Database.MigrateAsync();
    }
}
