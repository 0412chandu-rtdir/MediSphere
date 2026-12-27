using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.Fhir.Application.Services;
using MediSphere.Identity.Application.Services;

namespace MediSphere.Api.Controllers;

/// <summary>
/// Read-only FHIR R4 endpoint surface. Returns mapped FHIR resources
/// (Patient, Practitioner, Appointment, Encounter) scoped to the caller's tenant.
/// Interoperability foundation — a future full FHIR server (search, paging,
/// capability statement) builds on these mappings.
/// </summary>
[ApiController]
[Route("api/v1/fhir")]
[Authorize]
public class FhirController : ControllerBase
{
    private readonly IFhirService _fhir;
    private readonly ICurrentUserService _currentUser;

    public FhirController(IFhirService fhir, ICurrentUserService currentUser)
    {
        _fhir        = fhir;
        _currentUser = currentUser;
    }

    [HttpGet("Patient/{id:guid}")]
    public async Task<IActionResult> GetPatient(Guid id, CancellationToken ct)
    {
        var result = await _fhir.GetPatientAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpGet("Practitioner/{id:guid}")]
    public async Task<IActionResult> GetPractitioner(Guid id, CancellationToken ct)
    {
        var result = await _fhir.GetPractitionerAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpGet("Appointment/{id:guid}")]
    public async Task<IActionResult> GetAppointment(Guid id, CancellationToken ct)
    {
        var result = await _fhir.GetAppointmentAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpGet("Encounter/{id:guid}")]
    public async Task<IActionResult> GetEncounter(Guid id, CancellationToken ct)
    {
        var result = await _fhir.GetEncounterAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }
}
