using MediSphere.Common;
using MediSphere.Fhir.Application.DTOs;

namespace MediSphere.Fhir.Application.Services;

/// <summary>
/// Read-only FHIR R4 service. Maps internal domain data to FHIR resources.
/// Does not persist anything — all reads are tenant-scoped.
/// </summary>
public interface IFhirService
{
    Task<Result<FhirPatient>>      GetPatientAsync     (Guid patientId,     Guid tenantId, CancellationToken ct = default);
    Task<Result<FhirPractitioner>> GetPractitionerAsync(Guid providerId,    Guid tenantId, CancellationToken ct = default);
    Task<Result<FhirAppointment>>  GetAppointmentAsync (Guid appointmentId, Guid tenantId, CancellationToken ct = default);
    Task<Result<FhirEncounter>>    GetEncounterAsync   (Guid encounterId,   Guid tenantId, CancellationToken ct = default);
}
