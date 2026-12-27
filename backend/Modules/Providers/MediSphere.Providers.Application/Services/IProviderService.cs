using MediSphere.Common;
using MediSphere.Providers.Application.DTOs;

namespace MediSphere.Providers.Application.Services;

public interface IProviderService
{
    Task<Result<ProviderSummary>> CreateAsync(CreateProviderRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<ProviderDetail>> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<Result<ProviderDetail>> UpdateAsync(Guid id, UpdateProviderRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<PagedList<ProviderSummary>>> ListAsync(int page, int pageSize, Guid tenantId, CancellationToken ct = default);
    Task<Result<ScheduleResponse>> AddScheduleAsync(Guid providerId, AddScheduleRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<IEnumerable<AvailableSlot>>> GetAvailableSlotsAsync(Guid providerId, DateOnly date, Guid tenantId, CancellationToken ct = default);
    Task<Result> DeactivateAsync(Guid id, Guid tenantId, CancellationToken ct = default);
}
