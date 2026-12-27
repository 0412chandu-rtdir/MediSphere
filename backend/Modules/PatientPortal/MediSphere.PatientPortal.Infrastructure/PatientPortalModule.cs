using Microsoft.Extensions.DependencyInjection;
using MediSphere.PatientPortal.Application.Services;
using MediSphere.PatientPortal.Infrastructure.Services;

namespace MediSphere.PatientPortal.Infrastructure;

public static class PatientPortalModule
{
    /// <summary>
    /// PatientPortal uses existing module DbContexts -- no new DB context or migration needed.
    /// Just register the service.
    /// </summary>
    public static IServiceCollection AddPatientPortalModule(this IServiceCollection services)
    {
        services.AddScoped<IPatientPortalService, PatientPortalService>();
        return services;
    }
}
