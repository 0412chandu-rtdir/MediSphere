using MediSphere.Billing.Application.DTOs;
using MediSphere.Common;

namespace MediSphere.Billing.Application.Services;

public interface IBillingService
{
    // Invoices
    Task<Result<InvoiceDetail>> CreateInvoiceAsync(CreateInvoiceRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<PagedList<InvoiceSummary>>> ListInvoicesAsync(Guid tenantId, int page, int pageSize, Guid? patientId = null, string? status = null, CancellationToken ct = default);
    Task<Result<InvoiceDetail>> GetInvoiceByIdAsync(Guid invoiceId, Guid tenantId, CancellationToken ct = default);
    Task<Result<InvoiceDetail>> IssueInvoiceAsync(Guid invoiceId, Guid tenantId, CancellationToken ct = default);
    Task<Result<InvoiceDetail>> RecordPaymentAsync(Guid invoiceId, RecordPaymentRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result> CancelInvoiceAsync(Guid invoiceId, string? reason, Guid tenantId, CancellationToken ct = default);

    // Insurance
    Task<Result<InsurancePolicyDto>> AddInsurancePolicyAsync(AddInsurancePolicyRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<IEnumerable<InsurancePolicyDto>>> GetPatientInsuranceAsync(Guid patientId, Guid tenantId, CancellationToken ct = default);
    Task<Result> DeactivateInsurancePolicyAsync(Guid policyId, Guid tenantId, CancellationToken ct = default);
}
