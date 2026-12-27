using Microsoft.EntityFrameworkCore;
using MediSphere.Common;
using MediSphere.Prescriptions.Application.DTOs;
using MediSphere.Prescriptions.Application.Services;
using MediSphere.Prescriptions.Domain.Entities;
using MediSphere.Prescriptions.Infrastructure.Persistence;

namespace MediSphere.Prescriptions.Infrastructure.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly PrescriptionDbContext _db;

    public PrescriptionService(PrescriptionDbContext db) => _db = db;

    public async Task<Result<PrescriptionDetail>> CreateAsync(
        CreatePrescriptionRequest req, Guid tenantId, Guid providerId, CancellationToken ct = default)
    {
        var prescription = Prescription.Create(
            tenantId, req.PatientId, providerId, req.EncounterId, req.Notes);

        foreach (var item in req.Items)
        {
            prescription.AddItem(
                item.MedicationName, item.GenericName, item.Dosage,
                item.Route, item.Frequency,
                item.DurationValue, item.DurationUnit,
                item.RefillsAllowed, item.Instructions);
        }

        if (prescription.Items.Any())
            prescription.Activate();

        _db.Prescriptions.Add(prescription);
        await _db.SaveChangesAsync(ct);

        return Result<PrescriptionDetail>.Success(ToDetail(prescription));
    }

    public async Task<Result<PrescriptionDetail>> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var rx = await LoadFull(id, tenantId, ct);
        return rx is null
            ? Result<PrescriptionDetail>.Failure("Prescription not found.")
            : Result<PrescriptionDetail>.Success(ToDetail(rx));
    }

    public async Task<Result<PagedList<PrescriptionSummary>>> ListForPatientAsync(
        Guid patientId, Guid tenantId, int page, int pageSize, CancellationToken ct = default)
    {
        var q = _db.Prescriptions
            .Where(p => p.TenantId == tenantId && p.PatientId == patientId);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(p => p.IssuedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Include(p => p.Items)
            .ToListAsync(ct);

        return Result<PagedList<PrescriptionSummary>>.Success(
            new PagedList<PrescriptionSummary>(items.Select(ToSummary).ToList(), total, page, pageSize));
    }

    public async Task<Result<PrescriptionItemResponse>> AddItemAsync(
        Guid prescriptionId, AddItemRequest req, Guid tenantId, CancellationToken ct = default)
    {
        var rx = await LoadFull(prescriptionId, tenantId, ct);
        if (rx is null) return Result<PrescriptionItemResponse>.Failure("Prescription not found.");

        try
        {
            var item = rx.AddItem(
                req.MedicationName, req.GenericName, req.Dosage,
                req.Route, req.Frequency, req.DurationValue, req.DurationUnit,
                req.RefillsAllowed, req.Instructions);
            await _db.SaveChangesAsync(ct);
            return Result<PrescriptionItemResponse>.Success(ToItemResponse(item));
        }
        catch (InvalidOperationException ex) { return Result<PrescriptionItemResponse>.Failure(ex.Message); }
    }

    public async Task<Result<PrescriptionDetail>> ActivateAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var rx = await LoadFull(id, tenantId, ct);
        if (rx is null) return Result<PrescriptionDetail>.Failure("Prescription not found.");

        try { rx.Activate(); }
        catch (InvalidOperationException ex) { return Result<PrescriptionDetail>.Failure(ex.Message); }

        await _db.SaveChangesAsync(ct);
        return Result<PrescriptionDetail>.Success(ToDetail(rx));
    }

    public async Task<Result> CancelAsync(Guid id, CancelPrescriptionRequest req, Guid tenantId, CancellationToken ct = default)
    {
        var rx = await _db.Prescriptions.FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct);
        if (rx is null) return Result.Failure("Prescription not found.");

        try { rx.Cancel(req.Reason); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> UseRefillAsync(Guid prescriptionId, Guid itemId, Guid tenantId, CancellationToken ct = default)
    {
        var rx = await LoadFull(prescriptionId, tenantId, ct);
        if (rx is null) return Result.Failure("Prescription not found.");

        var item = rx.Items.FirstOrDefault(i => i.Id == itemId);
        if (item is null) return Result.Failure("Prescription item not found.");

        try { item.UseRefill(); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private Task<Prescription?> LoadFull(Guid id, Guid tenantId, CancellationToken ct)
        => _db.Prescriptions
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct);

    private static PrescriptionSummary ToSummary(Prescription p) => new(
        p.Id, p.PatientId, p.ProviderId, p.EncounterId,
        p.Status.ToString(), p.Items.Count,
        p.IssuedAt, p.ExpiresAt, p.CreatedAt);

    private static PrescriptionDetail ToDetail(Prescription p) => new(
        p.Id, p.TenantId, p.PatientId, p.ProviderId, p.EncounterId,
        p.Status.ToString(), p.Notes,
        p.IssuedAt, p.ExpiresAt,
        p.Items.Select(ToItemResponse),
        p.CreatedAt, p.UpdatedAt);

    private static PrescriptionItemResponse ToItemResponse(Domain.Entities.PrescriptionItem i) => new(
        i.Id, i.MedicationName, i.GenericName, i.Dosage,
        i.Route.ToString(), i.Frequency.ToString(),
        i.DurationValue, i.DurationUnit.ToString(),
        i.RefillsAllowed, i.RefillsUsed, i.RefillsRemaining,
        i.Instructions);
}
