using MediSphere.Common;
using MediSphere.Patients.Application.DTOs;

namespace MediSphere.Patients.Application.Services;

public interface IPatientService
{
    Task<Result<PatientSummary>> RegisterAsync(RegisterPatientRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<PatientDetail>> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<Result<PatientDetail>> UpdateAsync(Guid id, UpdatePatientRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<PagedList<PatientSummary>>> SearchAsync(string? query, int page, int pageSize, Guid tenantId, CancellationToken ct = default);
    Task<Result<AllergyResponse>> AddAllergyAsync(Guid patientId, AddAllergyRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<ContactResponse>> AddContactAsync(Guid patientId, AddContactRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result> DeactivateAsync(Guid id, Guid tenantId, CancellationToken ct = default);
}
