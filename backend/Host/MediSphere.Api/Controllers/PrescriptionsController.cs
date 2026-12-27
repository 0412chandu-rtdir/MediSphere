using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.Identity.Application.Services;
using MediSphere.Prescriptions.Application.DTOs;
using MediSphere.Prescriptions.Application.Services;

namespace MediSphere.Api.Controllers;

[ApiController]
[Route("api/v1/prescriptions")]
[Authorize]
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionService _prescriptionService;
    private readonly ICurrentUserService _currentUser;

    public PrescriptionsController(IPrescriptionService prescriptionService, ICurrentUserService currentUser)
    {
        _prescriptionService = prescriptionService;
        _currentUser         = currentUser;
    }

    /// <summary>Create a prescription with one or more medication items.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePrescriptionRequest request, CancellationToken ct)
    {
        var result = await _prescriptionService.CreateAsync(
            request, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Get prescription detail including all medication items.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _prescriptionService.GetByIdAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>List prescriptions for a patient.</summary>
    [HttpGet("patient/{patientId:guid}")]
    public async Task<IActionResult> ListForPatient(
        Guid patientId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _prescriptionService.ListForPatientAsync(
            patientId, _currentUser.TenantId, page, pageSize, ct);
        return Ok(result.Value);
    }

    /// <summary>Add a medication item to an existing draft prescription.</summary>
    [HttpPost("{id:guid}/items")]
    public async Task<IActionResult> AddItem(Guid id, [FromBody] AddItemRequest request, CancellationToken ct)
    {
        var result = await _prescriptionService.AddItemAsync(id, request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Activate a draft prescription (makes it dispensable).</summary>
    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        var result = await _prescriptionService.ActivateAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Cancel a prescription.</summary>
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelPrescriptionRequest request, CancellationToken ct)
    {
        var result = await _prescriptionService.CancelAsync(id, request, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Record a refill used on a specific medication item.</summary>
    [HttpPost("{id:guid}/items/{itemId:guid}/refill")]
    public async Task<IActionResult> UseRefill(Guid id, Guid itemId, CancellationToken ct)
    {
        var result = await _prescriptionService.UseRefillAsync(id, itemId, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }
}
