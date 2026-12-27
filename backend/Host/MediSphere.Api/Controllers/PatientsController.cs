using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.Identity.Application.Services;
using MediSphere.Patients.Application.DTOs;
using MediSphere.Patients.Application.Services;

namespace MediSphere.Api.Controllers;

[ApiController]
[Route("api/v1/patients")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;
    private readonly ICurrentUserService _currentUser;

    public PatientsController(IPatientService patientService, ICurrentUserService currentUser)
    {
        _patientService = patientService;
        _currentUser    = currentUser;
    }

    /// <summary>Register a new patient in the caller's organization.</summary>
    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterPatientRequest request, CancellationToken ct)
    {
        var result = await _patientService.RegisterAsync(request, _currentUser.TenantId, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Search patients by name, MRN or email.</summary>
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _patientService.SearchAsync(q, page, pageSize, _currentUser.TenantId, ct);
        return Ok(result.Value);
    }

    /// <summary>Get full patient detail.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _patientService.GetByIdAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>Update patient demographics and contact info.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePatientRequest request, CancellationToken ct)
    {
        var result = await _patientService.UpdateAsync(id, request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Add an allergy to a patient's record.</summary>
    [HttpPost("{id:guid}/allergies")]
    public async Task<IActionResult> AddAllergy(Guid id, [FromBody] AddAllergyRequest request, CancellationToken ct)
    {
        var result = await _patientService.AddAllergyAsync(id, request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Add an emergency contact to a patient.</summary>
    [HttpPost("{id:guid}/contacts")]
    public async Task<IActionResult> AddContact(Guid id, [FromBody] AddContactRequest request, CancellationToken ct)
    {
        var result = await _patientService.AddContactAsync(id, request, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Deactivate a patient (soft delete).</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        var result = await _patientService.DeactivateAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }
}
