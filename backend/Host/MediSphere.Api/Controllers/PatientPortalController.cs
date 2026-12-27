using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.Identity.Application.Services;
using MediSphere.PatientPortal.Application.Services;

namespace MediSphere.Api.Controllers;

/// <summary>
/// Patient-facing portal API.
/// Every endpoint is scoped to the authenticated patient only.
/// A patient cannot access any other patient's data.
/// </summary>
[ApiController]
[Route("api/v1/portal")]
[Authorize(Roles = "Patient")]
public class PatientPortalController : ControllerBase
{
    private readonly IPatientPortalService _portalService;
    private readonly ICurrentUserService   _currentUser;

    public PatientPortalController(
        IPatientPortalService portalService,
        ICurrentUserService currentUser)
    {
        _portalService = portalService;
        _currentUser   = currentUser;
    }

    /// <summary>Patient portal dashboard: profile summary + upcoming appointments + active Rx.</summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        var result = await _portalService.GetDashboardAsync(
            _currentUser.UserId, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>Patient's own profile, allergies and emergency contacts.</summary>
    [HttpGet("profile")]
    public async Task<IActionResult> Profile(CancellationToken ct)
    {
        var result = await _portalService.GetProfileAsync(
            _currentUser.UserId, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>All appointments for this patient, paged.</summary>
    [HttpGet("appointments")]
    public async Task<IActionResult> Appointments(
        [FromQuery] bool upcomingOnly = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _portalService.GetAppointmentsAsync(
            _currentUser.UserId, _currentUser.TenantId, page, pageSize, upcomingOnly, ct);
        return Ok(result.Value);
    }

    /// <summary>Signed clinical encounters visible to this patient.</summary>
    [HttpGet("encounters")]
    public async Task<IActionResult> Encounters(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _portalService.GetEncountersAsync(
            _currentUser.UserId, _currentUser.TenantId, page, pageSize, ct);
        return Ok(result.Value);
    }

    /// <summary>
    /// Full detail of one encounter.
    /// Only returns signed records; draft/in-progress are hidden from patients.
    /// </summary>
    [HttpGet("encounters/{id:guid}")]
    public async Task<IActionResult> EncounterDetail(Guid id, CancellationToken ct)
    {
        var result = await _portalService.GetEncounterDetailAsync(
            id, _currentUser.UserId, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>Patient's prescriptions (active and past, excluding cancelled).</summary>
    [HttpGet("prescriptions")]
    public async Task<IActionResult> Prescriptions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _portalService.GetPrescriptionsAsync(
            _currentUser.UserId, _currentUser.TenantId, page, pageSize, ct);
        return Ok(result.Value);
    }
}
