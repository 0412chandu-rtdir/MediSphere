using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.Appointments.Application.DTOs;
using MediSphere.Appointments.Application.Services;
using MediSphere.Identity.Application.Services;

namespace MediSphere.Api.Controllers;

[ApiController]
[Route("api/v1/appointments")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly ICurrentUserService _currentUser;

    public AppointmentsController(IAppointmentService appointmentService, ICurrentUserService currentUser)
    {
        _appointmentService = appointmentService;
        _currentUser        = currentUser;
    }

    /// <summary>Book a new appointment. Checks for provider overlap server-side.</summary>
    [HttpPost]
    public async Task<IActionResult> Book([FromBody] BookAppointmentRequest request, CancellationToken ct)
    {
        var result = await _appointmentService.BookAsync(
            request, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>List appointments with optional filters.</summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid? patientId,
        [FromQuery] Guid? providerId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _appointmentService.ListAsync(
            _currentUser.TenantId, page, pageSize,
            patientId, providerId, from, to, status, ct);
        return Ok(result.Value);
    }

    /// <summary>Get a single appointment by id.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _appointmentService.GetByIdAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>Check in a patient who has arrived.</summary>
    [HttpPost("{id:guid}/check-in")]
    public async Task<IActionResult> CheckIn(Guid id, CancellationToken ct)
    {
        var result = await _appointmentService.CheckInAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Mark appointment as completed.</summary>
    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct)
    {
        var result = await _appointmentService.CompleteAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Cancel an appointment.</summary>
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelRequest request, CancellationToken ct)
    {
        var result = await _appointmentService.CancelAsync(
            id, request, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Reschedule to a new time slot.</summary>
    [HttpPost("{id:guid}/reschedule")]
    public async Task<IActionResult> Reschedule(Guid id, [FromBody] RescheduleRequest request, CancellationToken ct)
    {
        var result = await _appointmentService.RescheduleAsync(
            id, request, _currentUser.TenantId, _currentUser.UserId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Mark patient as no-show.</summary>
    [HttpPost("{id:guid}/no-show")]
    public async Task<IActionResult> MarkNoShow(Guid id, CancellationToken ct)
    {
        var result = await _appointmentService.MarkNoShowAsync(id, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }
}
