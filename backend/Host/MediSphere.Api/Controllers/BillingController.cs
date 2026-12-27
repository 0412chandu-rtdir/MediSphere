using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.Billing.Application.DTOs;
using MediSphere.Billing.Application.Services;
using MediSphere.Identity.Application.Services;

namespace MediSphere.Api.Controllers;

[ApiController]
[Route("api/v1/billing")]
[Authorize]
public class BillingController : ControllerBase
{
    private readonly IBillingService _billingService;
    private readonly ICurrentUserService _currentUser;

    public BillingController(IBillingService billingService, ICurrentUserService currentUser)
    {
        _billingService = billingService;
        _currentUser    = currentUser;
    }

    /// <summary>Create a new invoice (starts as Draft).</summary>
    [HttpPost("invoices")]
    public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceRequest request, CancellationToken ct)
    {
        var result = await _billingService.CreateInvoiceAsync(request, _currentUser.TenantId, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetInvoice), new { id = result.Value!.Id }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>List invoices with optional patient or status filters.</summary>
    [HttpGet("invoices")]
    public async Task<IActionResult> ListInvoices(
        [FromQuery] Guid? patientId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _billingService.ListInvoicesAsync(
            _currentUser.TenantId, page, pageSize, patientId, status, ct);
        return Ok(result.Value);
    }

    /// <summary>Get a single invoice by id.</summary>
    [HttpGet("invoices/{id:guid}")]
    public async Task<IActionResult> GetInvoice(Guid id, CancellationToken ct)
    {
        var result = await _billingService.GetInvoiceByIdAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>Issue (publish) a draft invoice to the patient.</summary>
    [HttpPost("invoices/{id:guid}/issue")]
    public async Task<IActionResult> IssueInvoice(Guid id, CancellationToken ct)
    {
        var result = await _billingService.IssueInvoiceAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Record a payment against an invoice.</summary>
    [HttpPost("invoices/{id:guid}/payments")]
    public async Task<IActionResult> RecordPayment(
        Guid id, [FromBody] RecordPaymentRequest request, CancellationToken ct)
    {
        var result = await _billingService.RecordPaymentAsync(id, request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Cancel an invoice.</summary>
    [HttpPost("invoices/{id:guid}/cancel")]
    public async Task<IActionResult> CancelInvoice(
        Guid id, [FromBody] CancelInvoiceRequest request, CancellationToken ct)
    {
        var result = await _billingService.CancelInvoiceAsync(id, request.Reason, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Add an insurance policy for a patient.</summary>
    [HttpPost("insurance")]
    public async Task<IActionResult> AddInsurance([FromBody] AddInsurancePolicyRequest request, CancellationToken ct)
    {
        var result = await _billingService.AddInsurancePolicyAsync(request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Get all insurance policies for a patient.</summary>
    [HttpGet("insurance/{patientId:guid}")]
    public async Task<IActionResult> GetPatientInsurance(Guid patientId, CancellationToken ct)
    {
        var result = await _billingService.GetPatientInsuranceAsync(patientId, _currentUser.TenantId, ct);
        return Ok(result.Value);
    }

    /// <summary>Deactivate an insurance policy.</summary>
    [HttpDelete("insurance/{id:guid}")]
    public async Task<IActionResult> DeactivateInsurance(Guid id, CancellationToken ct)
    {
        var result = await _billingService.DeactivateInsurancePolicyAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }
}

public record CancelInvoiceRequest(string? Reason);
