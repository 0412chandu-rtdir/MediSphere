using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.Identity.Application.Services;
using MediSphere.Providers.Application.DTOs;
using MediSphere.Providers.Application.Services;

namespace MediSphere.Api.Controllers;

[ApiController]
[Route("api/v1/providers")]
[Authorize]
public class ProvidersController : ControllerBase
{
    private readonly IProviderService _providerService;
    private readonly ICurrentUserService _currentUser;

    public ProvidersController(IProviderService providerService, ICurrentUserService currentUser)
    {
        _providerService = providerService;
        _currentUser     = currentUser;
    }

    /// <summary>Create a provider profile for a user in this organization.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProviderRequest request, CancellationToken ct)
    {
        var result = await _providerService.CreateAsync(request, _currentUser.TenantId, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>List all providers in this organization.</summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _providerService.ListAsync(page, pageSize, _currentUser.TenantId, ct);
        return Ok(result.Value);
    }

    /// <summary>Get provider detail including schedule.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _providerService.GetByIdAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>Update provider profile.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProviderRequest request, CancellationToken ct)
    {
        var result = await _providerService.UpdateAsync(id, request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Add a weekly availability block to a provider's schedule.</summary>
    [HttpPost("{id:guid}/schedules")]
    public async Task<IActionResult> AddSchedule(Guid id, [FromBody] AddScheduleRequest request, CancellationToken ct)
    {
        var result = await _providerService.AddScheduleAsync(id, request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Get available booking slots for a provider on a date.</summary>
    [HttpGet("{id:guid}/slots")]
    public async Task<IActionResult> GetSlots(
        Guid id,
        [FromQuery] DateOnly date,
        CancellationToken ct)
    {
        var result = await _providerService.GetAvailableSlotsAsync(id, date, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Deactivate a provider.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        var result = await _providerService.DeactivateAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }
}
