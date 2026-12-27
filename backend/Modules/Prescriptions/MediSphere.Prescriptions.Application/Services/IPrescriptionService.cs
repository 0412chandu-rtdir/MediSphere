using MediSphere.Common;
using MediSphere.Prescriptions.Application.DTOs;

namespace MediSphere.Prescriptions.Application.Services;

public interface IPrescriptionService
{
    Task<Result<PrescriptionDetail>> CreateAsync(CreatePrescriptionRequest request, Guid tenantId, Guid providerId, CancellationToken ct = default);
    Task<Result<PrescriptionDetail>> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<Result<PagedList<PrescriptionSummary>>> ListForPatientAsync(Guid patientId, Guid tenantId, int page, int pageSize, CancellationToken ct = default);
    Task<Result<PrescriptionItemResponse>> AddItemAsync(Guid prescriptionId, AddItemRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<PrescriptionDetail>> ActivateAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<Result> CancelAsync(Guid id, CancelPrescriptionRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result> UseRefillAsync(Guid prescriptionId, Guid itemId, Guid tenantId, CancellationToken ct = default);
}
