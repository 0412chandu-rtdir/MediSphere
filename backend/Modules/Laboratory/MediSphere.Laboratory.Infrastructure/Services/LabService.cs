using Microsoft.EntityFrameworkCore;
using MediSphere.Common;
using MediSphere.Laboratory.Application.DTOs;
using MediSphere.Laboratory.Application.Services;
using MediSphere.Laboratory.Domain.Entities;
using MediSphere.Laboratory.Domain.Enums;
using MediSphere.Laboratory.Infrastructure.Data;

namespace MediSphere.Laboratory.Infrastructure.Services;

public class LabService : ILabService
{
    private readonly LaboratoryDbContext _db;

    public LabService(LaboratoryDbContext db) => _db = db;

    // ── Catalog ──────────────────────────────────────────────────────────────

    public async Task<Result<IEnumerable<LabTestCatalogDto>>> GetCatalogAsync(CancellationToken ct = default)
    {
        var tests = await _db.LabTestCatalog
            .Where(t => t.IsActive)
            .OrderBy(t => t.Name)
            .ToListAsync(ct);

        return Result<IEnumerable<LabTestCatalogDto>>.Success(tests.Select(MapCatalog));
    }

    // ── Orders ───────────────────────────────────────────────────────────────

    public async Task<Result<LabOrderDetail>> PlaceOrderAsync(
        PlaceLabOrderRequest request, Guid tenantId, Guid orderedByUserId, CancellationToken ct = default)
    {
        if (!request.TestCatalogIds.Any())
            return Result<LabOrderDetail>.Failure("At least one test must be selected.");

        var tests = await _db.LabTestCatalog
            .Where(t => request.TestCatalogIds.Contains(t.Id) && t.IsActive)
            .ToListAsync(ct);

        if (tests.Count != request.TestCatalogIds.Count())
            return Result<LabOrderDetail>.Failure("One or more selected tests are not available.");

        var order = LabOrder.Create(tenantId, request.PatientId, request.ProviderId,
            request.Priority, request.EncounterId, request.Notes);

        foreach (var test in tests)
        {
            var addResult = order.AddItem(test.Id, test.Code, test.Name, test.Price);
            if (!addResult.IsSuccess)
                return Result<LabOrderDetail>.Failure(addResult.Error!);
        }

        _db.LabOrders.Add(order);
        await _db.SaveChangesAsync(ct);

        var detail = await GetOrderDetailAsync(order.Id, tenantId, ct);
        return Result<LabOrderDetail>.Success(detail!);
    }

    public async Task<Result<PagedList<LabOrderSummary>>> ListOrdersAsync(
        Guid tenantId, int page, int pageSize,
        Guid? patientId = null, string? status = null, CancellationToken ct = default)
    {
        var query = _db.LabOrders
            .Include(o => o.Items)
            .Where(o => o.TenantId == tenantId);

        if (patientId.HasValue) query = query.Where(o => o.PatientId == patientId.Value);
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<LabOrderStatus>(status, out var s))
            query = query.Where(o => o.Status == s);

        query = query.OrderByDescending(o => o.OrderedAt);
        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        var summaries = items.Select(o => new LabOrderSummary(
            o.Id, o.PatientId, $"Patient {o.PatientId}", // resolved by patient service in Phase 7
            o.ProviderId, $"Provider {o.ProviderId}",
            o.OrderNumber, o.Status.ToString(), o.Priority.ToString(),
            o.OrderedAt, o.CollectedAt, o.CompletedAt, o.Items.Count));

        return Result<PagedList<LabOrderSummary>>.Success(
            new PagedList<LabOrderSummary>(summaries.ToList(), total, page, pageSize));
    }

    public async Task<Result<LabOrderDetail>> GetOrderByIdAsync(Guid orderId, Guid tenantId, CancellationToken ct = default)
    {
        var detail = await GetOrderDetailAsync(orderId, tenantId, ct);
        return detail is not null
            ? Result<LabOrderDetail>.Success(detail)
            : Result<LabOrderDetail>.Failure("Lab order not found.");
    }

    public async Task<Result> CollectSampleAsync(Guid orderId, Guid tenantId, CancellationToken ct = default)
    {
        var order = await FindOrderAsync(orderId, tenantId, ct);
        if (order is null) return Result.Failure("Lab order not found.");
        var r = order.MarkSampleCollected();
        if (!r.IsSuccess) return r;
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> StartProcessingAsync(Guid orderId, Guid tenantId, CancellationToken ct = default)
    {
        var order = await FindOrderAsync(orderId, tenantId, ct);
        if (order is null) return Result.Failure("Lab order not found.");
        var r = order.StartProcessing();
        if (!r.IsSuccess) return r;
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> CompleteOrderAsync(Guid orderId, Guid tenantId, CancellationToken ct = default)
    {
        var order = await FindOrderAsync(orderId, tenantId, ct);
        if (order is null) return Result.Failure("Lab order not found.");
        var r = order.Complete();
        if (!r.IsSuccess) return r;
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> CancelOrderAsync(Guid orderId, string reason, Guid tenantId, CancellationToken ct = default)
    {
        var order = await FindOrderAsync(orderId, tenantId, ct);
        if (order is null) return Result.Failure("Lab order not found.");
        var r = order.Cancel(reason);
        if (!r.IsSuccess) return r;
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    // ── Results ──────────────────────────────────────────────────────────────

    public async Task<Result<LabResultDto>> RecordResultAsync(
        RecordResultRequest request, Guid tenantId, CancellationToken ct = default)
    {
        // Verify item belongs to a tenant-scoped order
        var item = await _db.LabOrderItems
            .Include(i => i.Result)
            .FirstOrDefaultAsync(i =>
                i.Id == request.LabOrderItemId &&
                _db.LabOrders.Any(o => o.Id == i.LabOrderId && o.TenantId == tenantId), ct);

        if (item is null) return Result<LabResultDto>.Failure("Lab order item not found.");
        if (item.Result is not null) return Result<LabResultDto>.Failure("Result already recorded for this item.");

        var result = LabResult.Create(item.Id, request.Value, request.Unit,
            request.ReferenceRange, request.Interpretation, request.Notes);

        _db.LabResults.Add(result);
        await _db.SaveChangesAsync(ct);
        return Result<LabResultDto>.Success(MapResult(result));
    }

    public async Task<Result<LabResultDto>> VerifyResultAsync(
        Guid resultId, Guid verifiedByProviderId, Guid tenantId, CancellationToken ct = default)
    {
        var result = await FindResultAsync(resultId, tenantId, ct);
        if (result is null) return Result<LabResultDto>.Failure("Lab result not found.");
        var r = result.Verify(verifiedByProviderId);
        if (!r.IsSuccess) return Result<LabResultDto>.Failure(r.Error!);
        await _db.SaveChangesAsync(ct);
        return Result<LabResultDto>.Success(MapResult(result));
    }

    public async Task<Result<LabResultDto>> CorrectResultAsync(
        Guid resultId, CorrectResultRequest request, Guid tenantId, CancellationToken ct = default)
    {
        var result = await FindResultAsync(resultId, tenantId, ct);
        if (result is null) return Result<LabResultDto>.Failure("Lab result not found.");
        var r = result.Correct(request.NewValue, request.Notes);
        if (!r.IsSuccess) return Result<LabResultDto>.Failure(r.Error!);
        await _db.SaveChangesAsync(ct);
        return Result<LabResultDto>.Success(MapResult(result));
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private async Task<LabOrder?> FindOrderAsync(Guid id, Guid tenantId, CancellationToken ct) =>
        await _db.LabOrders.Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && o.TenantId == tenantId, ct);

    private async Task<LabResult?> FindResultAsync(Guid resultId, Guid tenantId, CancellationToken ct) =>
        await _db.LabResults
            .FirstOrDefaultAsync(r =>
                r.Id == resultId &&
                _db.LabOrderItems.Any(i =>
                    i.Id == r.LabOrderItemId &&
                    _db.LabOrders.Any(o => o.Id == i.LabOrderId && o.TenantId == tenantId)), ct);

    private async Task<LabOrderDetail?> GetOrderDetailAsync(Guid orderId, Guid tenantId, CancellationToken ct)
    {
        var order = await _db.LabOrders
            .Include(o => o.Items).ThenInclude(i => i.Result)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId, ct);

        if (order is null) return null;

        return new LabOrderDetail(
            order.Id, order.TenantId, order.PatientId,
            $"Patient {order.PatientId}", $"MRN-{order.PatientId.ToString()[..6].ToUpper()}",
            order.ProviderId, $"Provider {order.ProviderId}",
            order.EncounterId, order.OrderNumber,
            order.Status.ToString(), order.Priority.ToString(),
            order.Notes, order.OrderedAt, order.CollectedAt,
            order.CompletedAt, order.CancelledAt, order.CancellationReason,
            order.Items.Select(MapItem),
            order.CreatedAt, order.UpdatedAt);
    }

    private static LabTestCatalogDto MapCatalog(LabTestCatalog t) =>
        new(t.Id, t.Code, t.Name, t.Description,
            t.SampleType.ToString(), t.Unit, t.ReferenceMin, t.ReferenceMax, t.Price, t.IsActive);

    private static LabOrderItemDto MapItem(LabOrderItem i) =>
        new(i.Id, i.TestCatalogId, i.TestCode, i.TestName, i.Price,
            i.Result is null ? null : MapResult(i.Result));

    private static LabResultDto MapResult(LabResult r) =>
        new(r.Id, r.LabOrderItemId, r.Status.ToString(), r.Interpretation.ToString(),
            r.Value, r.NumericValue, r.Unit, r.ReferenceRange, r.Notes,
            r.VerifiedByProviderId, r.VerifiedAt, r.ReportedAt);
}
