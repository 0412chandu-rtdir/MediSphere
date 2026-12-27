using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediSphere.Notifications.Application.Services;
using MediSphere.Notifications.Infrastructure.Data;
using MediSphere.Notifications.Infrastructure.Services;

namespace MediSphere.Notifications.Infrastructure;

public static class NotificationsModule
{
    public static IServiceCollection AddNotificationsModule(
        this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<NotificationsDbContext>(opts =>
            opts.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        services.AddScoped<INotificationService, NotificationService>();
        return services;
    }

    public static async Task MigrateNotificationsAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NotificationsDbContext>();
        await db.Database.MigrateAsync();
    }
}
