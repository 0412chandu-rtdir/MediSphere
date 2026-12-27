using MediSphere.Common;
using MediSphere.Notifications.Application.DTOs;

namespace MediSphere.Notifications.Application.Services;

public interface INotificationService
{
    /// <summary>Send (persist) a notification to a user.</summary>
    Task<Result<NotificationDto>> SendAsync(SendNotificationRequest request, CancellationToken ct = default);

    /// <summary>List all notifications for a user, newest first.</summary>
    Task<Result<PagedList<NotificationDto>>> ListForUserAsync(
        Guid userId, Guid tenantId, int page, int pageSize, bool unreadOnly = false,
        CancellationToken ct = default);

    /// <summary>Get unread count + 10 most recent for the bell icon.</summary>
    Task<Result<NotificationSummaryDto>> GetSummaryAsync(Guid userId, Guid tenantId, CancellationToken ct = default);

    /// <summary>Mark a single notification as read.</summary>
    Task<Result> MarkReadAsync(Guid notificationId, Guid userId, Guid tenantId, CancellationToken ct = default);

    /// <summary>Mark all notifications for this user as read.</summary>
    Task<Result> MarkAllReadAsync(Guid userId, Guid tenantId, CancellationToken ct = default);
}
