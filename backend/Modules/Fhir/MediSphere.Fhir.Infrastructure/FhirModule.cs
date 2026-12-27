using Microsoft.Extensions.DependencyInjection;
using MediSphere.Fhir.Application.Services;
using MediSphere.Fhir.Infrastructure.Services;

namespace MediSphere.Fhir.Infrastructure;

public static class FhirModule
{
    /// <summary>
    /// FHIR R4 is a read-only projection over existing module DbContexts
    /// (Patients, Providers, Appointments, ClinicalRecords).
    /// No new database objects and no migration are needed.
    /// </summary>
    public static IServiceCollection AddFhirModule(this IServiceCollection services)
    {
        services.AddScoped<IFhirService, FhirService>();
        return services;
    }
}
