using MediSphere.Common;
using MediSphere.Laboratory.Application.DTOs;

namespace MediSphere.Laboratory.Application.Services;

public interface ILabService
{
    // Test catalog
    Task<Result<IEnumerable<LabTestCatalogDto>>> GetCatalogAsync(CancellationToken ct = default);

    // Orders
    Task<Result<LabOrderDetail>> PlaceOrderAsync(PlaceLabOrderRequest request, Guid tenantId, Guid orderedByUserId, CancellationToken ct = default);
    Task<Result<PagedList<LabOrderSummary>>> ListOrdersAsync(Guid tenantId, int page, int pageSize, Guid? patientId = null, string? status = null, CancellationToken ct = default);
    Task<Result<LabOrderDetail>> GetOrderByIdAsync(Guid orderId, Guid tenantId, CancellationToken ct = default);
    Task<Result> CollectSampleAsync(Guid orderId, Guid tenantId, CancellationToken ct = default);
    Task<Result> StartProcessingAsync(Guid orderId, Guid tenantId, CancellationToken ct = default);
    Task<Result> CompleteOrderAsync(Guid orderId, Guid tenantId, CancellationToken ct = default);
    Task<Result> CancelOrderAsync(Guid orderId, string reason, Guid tenantId, CancellationToken ct = default);

    // Results
    Task<Result<LabResultDto>> RecordResultAsync(RecordResultRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<LabResultDto>> VerifyResultAsync(Guid resultId, Guid verifiedByProviderId, Guid tenantId, CancellationToken ct = default);
    Task<Result<LabResultDto>> CorrectResultAsync(Guid resultId, CorrectResultRequest request, Guid tenantId, CancellationToken ct = default);
}
