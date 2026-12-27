using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.Identity.Application.Services;
using MediSphere.Notifications.Application.Services;

namespace MediSphere.Api.Controllers;

[ApiController]
[Route("api/v1/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notifications;
    private readonly ICurrentUserService _currentUser;

    public NotificationsController(INotificationService notifications, ICurrentUserService currentUser)
    {
        _notifications = notifications;
        _currentUser    = currentUser;
    }

    /// <summary>Unread count + 10 most recent notifications (bell icon).</summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken ct)
    {
        var result = await _notifications.GetSummaryAsync(_currentUser.UserId, _currentUser.TenantId, ct);
        return Ok(result.Value);
    }

    /// <summary>List notifications for the signed-in user, newest first.</summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _notifications.ListForUserAsync(
            _currentUser.UserId, _currentUser.TenantId, page, pageSize, unreadOnly, ct);
        return Ok(result.Value);
    }

    /// <summary>Mark a single notification as read.</summary>
    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken ct)
    {
        var result = await _notifications.MarkReadAsync(id, _currentUser.UserId, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : NotFound(new { error = result.Error });
    }

    /// <summary>Mark every notification for this user as read.</summary>
    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllRead(CancellationToken ct)
    {
        var result = await _notifications.MarkAllReadAsync(_currentUser.UserId, _currentUser.TenantId, ct);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }
}
