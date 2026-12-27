using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.ClinicalRecords.Application.DTOs;
using MediSphere.ClinicalRecords.Application.Services;
using MediSphere.Identity.Application.Services;

namespace MediSphere.Api.Controllers;

[ApiController]
[Route("api/v1/encounters")]
[Authorize]
public class EncountersController : ControllerBase
{
    private readonly IEncounterService _encounterService;
    private readonly ICurrentUserService _currentUser;

    public EncountersController(IEncounterService encounterService, ICurrentUserService currentUser)
    {
        _encounterService = encounterService;
        _currentUser      = currentUser;
    }

    /// <summary>Create a new clinical encounter.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEncounterRequest request, CancellationToken ct)
    {
        var result = await _encounterService.CreateAsync(request, _currentUser.TenantId, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Get full encounter detail including vitals, diagnoses, notes, plans.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _encounterService.GetByIdAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>List encounters for a specific patient.</summary>
    [HttpGet("patient/{patientId:guid}")]
    public async Task<IActionResult> ListForPatient(
        Guid patientId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _encounterService.ListForPatientAsync(
            patientId, _currentUser.TenantId, page, pageSize, ct);
        return Ok(result.Value);
    }

    /// <summary>Update the narrative (SOAP sections) of a draft/in-progress encounter.</summary>
    [HttpPut("{id:guid}/narrative")]
    public async Task<IActionResult> UpdateNarrative(Guid id, [FromBody] UpdateNarrativeRequest request, CancellationToken ct)
    {
        var result = await _encounterService.UpdateNarrativeAsync(id, request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Record a vital sign observation.</summary>
    [HttpPost("{id:guid}/vitals")]
    public async Task<IActionResult> RecordVital(Guid id, [FromBody] RecordVitalRequest request, CancellationToken ct)
    {
        var result = await _encounterService.RecordVitalAsync(
            id, request, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Add an ICD-10 coded diagnosis.</summary>
    [HttpPost("{id:guid}/diagnoses")]
    public async Task<IActionResult> AddDiagnosis(Guid id, [FromBody] AddDiagnosisRequest request, CancellationToken ct)
    {
        var result = await _encounterService.AddDiagnosisAsync(
            id, request, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Add a clinical note (SOAP, Progress, Nursing, etc.).</summary>
    [HttpPost("{id:guid}/notes")]
    public async Task<IActionResult> AddNote(Guid id, [FromBody] AddNoteRequest request, CancellationToken ct)
    {
        var result = await _encounterService.AddNoteAsync(
            id, request, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Add a treatment plan item.</summary>
    [HttpPost("{id:guid}/treatment-plans")]
    public async Task<IActionResult> AddTreatmentPlan(Guid id, [FromBody] AddTreatmentPlanRequest request, CancellationToken ct)
    {
        var result = await _encounterService.AddTreatmentPlanAsync(
            id, request, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>
    /// Sign the encounter. After signing, the record is immutable.
    /// Only the provider who created it may sign (enforced in service).
    /// </summary>
    [HttpPost("{id:guid}/sign")]
    public async Task<IActionResult> Sign(Guid id, CancellationToken ct)
    {
        var result = await _encounterService.SignAsync(id, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>
    /// Amend a signed encounter. Marks the original as Superseded and
    /// returns a new Draft encounter for the provider to edit.
    /// </summary>
    [HttpPost("{id:guid}/amend")]
    public async Task<IActionResult> Amend(Guid id, [FromBody] AmendEncounterRequest request, CancellationToken ct)
    {
        var result = await _encounterService.AmendAsync(
            id, request, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Cancel a draft or in-progress encounter.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        var result = await _encounterService.CancelAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }
}
