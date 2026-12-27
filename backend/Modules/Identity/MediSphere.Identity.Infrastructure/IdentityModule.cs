using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediSphere.Identity.Application.Services;
using MediSphere.Identity.Infrastructure.Entities;
using MediSphere.Identity.Infrastructure.Persistence;
using MediSphere.Identity.Infrastructure.Services;

namespace MediSphere.Identity.Infrastructure;

/// <summary>
/// DI registration for the Identity module.
/// Called once from Program.cs — keeps wiring out of the host.
/// </summary>
public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")!;

        services.AddDbContext<IdentityDbContext>(opts =>
            opts.UseSqlServer(connectionString));

        services.AddIdentity<ApplicationUser, ApplicationRole>(opts =>
        {
            opts.Password.RequireDigit           = true;
            opts.Password.RequireLowercase       = true;
            opts.Password.RequireUppercase       = true;
            opts.Password.RequireNonAlphanumeric = true;
            opts.Password.RequiredLength         = 8;
            opts.Lockout.MaxFailedAccessAttempts = 5;
            opts.Lockout.DefaultLockoutTimeSpan  = TimeSpan.FromMinutes(15);
            opts.User.RequireUniqueEmail         = true;
        })
        .AddEntityFrameworkStores<IdentityDbContext>()
        .AddDefaultTokenProviders();

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
