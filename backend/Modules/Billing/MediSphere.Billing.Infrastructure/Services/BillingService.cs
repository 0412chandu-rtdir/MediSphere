using Microsoft.EntityFrameworkCore;
using MediSphere.Billing.Application.DTOs;
using MediSphere.Billing.Application.Services;
using MediSphere.Billing.Domain.Entities;
using MediSphere.Billing.Domain.Enums;
using MediSphere.Billing.Infrastructure.Data;
using MediSphere.Common;

namespace MediSphere.Billing.Infrastructure.Services;

public class BillingService : IBillingService
{
    private readonly BillingDbContext _db;

    public BillingService(BillingDbContext db) => _db = db;

    // ── Invoices ─────────────────────────────────────────────────────────────

    public async Task<Result<InvoiceDetail>> CreateInvoiceAsync(
        CreateInvoiceRequest request, Guid tenantId, CancellationToken ct = default)
    {
        if (!request.Items.Any())
            return Result<InvoiceDetail>.Failure("Invoice must have at least one line item.");

        var invoice = Invoice.Create(tenantId, request.PatientId,
            request.EncounterId, request.AppointmentId, request.DueDays, request.Notes);

        foreach (var line in request.Items)
        {
            var r = invoice.AddItem(line.Description, line.CptCode, line.UnitPrice, line.Quantity);
            if (!r.IsSuccess) return Result<InvoiceDetail>.Failure(r.Error!);
        }

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync(ct);
        return Result<InvoiceDetail>.Success(await LoadDetailAsync(invoice.Id, tenantId, ct) ?? throw new InvalidOperationException());
    }

    public async Task<Result<PagedList<InvoiceSummary>>> ListInvoicesAsync(
        Guid tenantId, int page, int pageSize,
        Guid? patientId = null, string? status = null, CancellationToken ct = default)
    {
        var query = _db.Invoices.Where(i => i.TenantId == tenantId);
        if (patientId.HasValue) query = query.Where(i => i.PatientId == patientId.Value);
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<InvoiceStatus>(status, out var s))
            query = query.Where(i => i.Status == s);

        query = query.OrderByDescending(i => i.IssuedAt);
        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        var summaries = items.Select(i => new InvoiceSummary(
            i.Id, i.PatientId, $"Patient {i.PatientId}",
            i.InvoiceNumber, i.Status.ToString(),
            i.TotalAmount, i.PaidAmount, i.TotalAmount - i.PaidAmount,
            i.IssuedAt, i.DueDate));

        return Result<PagedList<InvoiceSummary>>.Success(
            new PagedList<InvoiceSummary>(summaries.ToList(), total, page, pageSize));
    }

    public async Task<Result<InvoiceDetail>> GetInvoiceByIdAsync(
        Guid invoiceId, Guid tenantId, CancellationToken ct = default)
    {
        var detail = await LoadDetailAsync(invoiceId, tenantId, ct);
        return detail is not null
            ? Result<InvoiceDetail>.Success(detail)
            : Result<InvoiceDetail>.Failure("Invoice not found.");
    }

    public async Task<Result<InvoiceDetail>> IssueInvoiceAsync(
        Guid invoiceId, Guid tenantId, CancellationToken ct = default)
    {
        var invoice = await FindAsync(invoiceId, tenantId, ct);
        if (invoice is null) return Result<InvoiceDetail>.Failure("Invoice not found.");
        var r = invoice.Issue();
        if (!r.IsSuccess) return Result<InvoiceDetail>.Failure(r.Error!);
        await _db.SaveChangesAsync(ct);
        return Result<InvoiceDetail>.Success(await LoadDetailAsync(invoiceId, tenantId, ct) ?? throw new InvalidOperationException());
    }

    public async Task<Result<InvoiceDetail>> RecordPaymentAsync(
        Guid invoiceId, RecordPaymentRequest request, Guid tenantId, CancellationToken ct = default)
    {
        var invoice = await FindAsync(invoiceId, tenantId, ct);
        if (invoice is null) return Result<InvoiceDetail>.Failure("Invoice not found.");
        var r = invoice.RecordPayment(request.Amount, request.Method, request.Reference);
        if (!r.IsSuccess) return Result<InvoiceDetail>.Failure(r.Error!);
        await _db.SaveChangesAsync(ct);
        return Result<InvoiceDetail>.Success(await LoadDetailAsync(invoiceId, tenantId, ct) ?? throw new InvalidOperationException());
    }

    public async Task<Result> CancelInvoiceAsync(
        Guid invoiceId, string? reason, Guid tenantId, CancellationToken ct = default)
    {
        var invoice = await FindAsync(invoiceId, tenantId, ct);
        if (invoice is null) return Result.Failure("Invoice not found.");
        var r = invoice.Cancel(reason);
        if (!r.IsSuccess) return r;
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    // ── Insurance ────────────────────────────────────────────────────────────

    public async Task<Result<InsurancePolicyDto>> AddInsurancePolicyAsync(
        AddInsurancePolicyRequest request, Guid tenantId, CancellationToken ct = default)
    {
        var policy = InsurancePolicy.Create(tenantId, request.PatientId, request.Type,
            request.PayerName, request.PolicyNumber, request.GroupNumber,
            request.SubscriberName, request.EffectiveDate, request.ExpirationDate);

        _db.InsurancePolicies.Add(policy);
        await _db.SaveChangesAsync(ct);
        return Result<InsurancePolicyDto>.Success(MapPolicy(policy));
    }

    public async Task<Result<IEnumerable<InsurancePolicyDto>>> GetPatientInsuranceAsync(
        Guid patientId, Guid tenantId, CancellationToken ct = default)
    {
        var policies = await _db.InsurancePolicies
            .Where(p => p.PatientId == patientId && p.TenantId == tenantId)
            .OrderBy(p => p.Type)
            .ToListAsync(ct);
        return Result<IEnumerable<InsurancePolicyDto>>.Success(policies.Select(MapPolicy));
    }

    public async Task<Result> DeactivateInsurancePolicyAsync(
        Guid policyId, Guid tenantId, CancellationToken ct = default)
    {
        var policy = await _db.InsurancePolicies
            .FirstOrDefaultAsync(p => p.Id == policyId && p.TenantId == tenantId, ct);
        if (policy is null) return Result.Failure("Insurance policy not found.");
        policy.Deactivate();
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private async Task<Invoice?> FindAsync(Guid id, Guid tenantId, CancellationToken ct) =>
        await _db.Invoices
            .Include(i => i.Items)
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.Id == id && i.TenantId == tenantId, ct);

    private async Task<InvoiceDetail?> LoadDetailAsync(Guid id, Guid tenantId, CancellationToken ct)
    {
        var inv = await _db.Invoices
            .Include(i => i.Items)
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.Id == id && i.TenantId == tenantId, ct);
        if (inv is null) return null;

        return new InvoiceDetail(
            inv.Id, inv.TenantId, inv.PatientId, $"Patient {inv.PatientId}",
            inv.EncounterId, inv.AppointmentId, inv.InvoiceNumber, inv.Status.ToString(),
            inv.SubTotal, inv.TaxAmount, inv.DiscountAmount, inv.TotalAmount,
            inv.PaidAmount, inv.TotalAmount - inv.PaidAmount,
            inv.IssuedAt, inv.DueDate, inv.PaidAt, inv.Notes,
            inv.Items.Select(MapItem),
            inv.Payments.Select(MapPayment),
            inv.CreatedAt, inv.UpdatedAt);
    }

    private static InvoiceItemDto MapItem(InvoiceItem i) =>
        new(i.Id, i.Description, i.CptCode, i.UnitPrice, i.Quantity, i.UnitPrice * i.Quantity);

    private static PaymentDto MapPayment(Payment p) =>
        new(p.Id, p.InvoiceId, p.Amount, p.Method.ToString(), p.Reference, p.PaidAt);

    private static InsurancePolicyDto MapPolicy(InsurancePolicy p) =>
        new(p.Id, p.PatientId, p.Type.ToString(), p.PayerName, p.PolicyNumber,
            p.GroupNumber, p.SubscriberName, p.EffectiveDate, p.ExpirationDate, p.IsActive);
}
