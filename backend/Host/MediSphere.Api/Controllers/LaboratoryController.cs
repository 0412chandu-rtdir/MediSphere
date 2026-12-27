using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.Identity.Application.Services;
using MediSphere.Laboratory.Application.DTOs;
using MediSphere.Laboratory.Application.Services;

namespace MediSphere.Api.Controllers;

[ApiController]
[Route("api/v1/laboratory")]
[Authorize]
public class LaboratoryController : ControllerBase
{
    private readonly ILabService _labService;
    private readonly ICurrentUserService _currentUser;

    public LaboratoryController(ILabService labService, ICurrentUserService currentUser)
    {
        _labService  = labService;
        _currentUser = currentUser;
    }

    /// <summary>Get available tests from the catalog.</summary>
    [HttpGet("catalog")]
    public async Task<IActionResult> GetCatalog(CancellationToken ct)
    {
        var result = await _labService.GetCatalogAsync(ct);
        return Ok(result.Value);
    }

    /// <summary>Place a new lab order.</summary>
    [HttpPost("orders")]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceLabOrderRequest request, CancellationToken ct)
    {
        var result = await _labService.PlaceOrderAsync(request, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetOrder), new { id = result.Value!.Id }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>List lab orders for this organization.</summary>
    [HttpGet("orders")]
    public async Task<IActionResult> ListOrders(
        [FromQuery] Guid? patientId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _labService.ListOrdersAsync(
            _currentUser.TenantId, page, pageSize, patientId, status, ct);
        return Ok(result.Value);
    }

    /// <summary>Get a single lab order by id.</summary>
    [HttpGet("orders/{id:guid}")]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken ct)
    {
        var result = await _labService.GetOrderByIdAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>Mark sample as collected.</summary>
    [HttpPost("orders/{id:guid}/collect")]
    public async Task<IActionResult> CollectSample(Guid id, CancellationToken ct)
    {
        var result = await _labService.CollectSampleAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Start processing the order.</summary>
    [HttpPost("orders/{id:guid}/process")]
    public async Task<IActionResult> StartProcessing(Guid id, CancellationToken ct)
    {
        var result = await _labService.StartProcessingAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Mark order as completed.</summary>
    [HttpPost("orders/{id:guid}/complete")]
    public async Task<IActionResult> CompleteOrder(Guid id, CancellationToken ct)
    {
        var result = await _labService.CompleteOrderAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Cancel a lab order.</summary>
    [HttpPost("orders/{id:guid}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid id, [FromBody] CancelLabOrderRequest request, CancellationToken ct)
    {
        var result = await _labService.CancelOrderAsync(id, request.Reason, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Record a result for a lab order item.</summary>
    [HttpPost("results")]
    public async Task<IActionResult> RecordResult([FromBody] RecordResultRequest request, CancellationToken ct)
    {
        var result = await _labService.RecordResultAsync(request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Verify (finalize) a lab result.</summary>
    [HttpPost("results/{id:guid}/verify")]
    public async Task<IActionResult> VerifyResult(Guid id, CancellationToken ct)
    {
        var result = await _labService.VerifyResultAsync(id, _currentUser.UserId, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Correct a finalized result.</summary>
    [HttpPost("results/{id:guid}/correct")]
    public async Task<IActionResult> CorrectResult(Guid id, [FromBody] CorrectResultRequest request, CancellationToken ct)
    {
        var result = await _labService.CorrectResultAsync(id, request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }
}

/// <summary>Thin request type for cancel — avoids polluting the DTO layer.</summary>
public record CancelLabOrderRequest(string Reason);
