using Microsoft.EntityFrameworkCore;
using MediSphere.Common;
using MediSphere.Notifications.Application.DTOs;
using MediSphere.Notifications.Application.Services;
using MediSphere.Notifications.Domain.Entities;
using MediSphere.Notifications.Domain.Enums;
using MediSphere.Notifications.Infrastructure.Data;

namespace MediSphere.Notifications.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly NotificationsDbContext _db;

    public NotificationService(NotificationsDbContext db) => _db = db;

    public async Task<Result<NotificationDto>> SendAsync(
        SendNotificationRequest request, CancellationToken ct = default)
    {
        var notification = Notification.Create(
            request.TenantId, request.RecipientUserId, request.Type,
            request.Title, request.Body, request.Channel,
            request.ActionUrl, request.ReferenceId, request.ReferenceType);

        notification.MarkSent();   // in-app: sent immediately on creation

        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync(ct);
        return Result<NotificationDto>.Success(Map(notification));
    }

    public async Task<Result<PagedList<NotificationDto>>> ListForUserAsync(
        Guid userId, Guid tenantId, int page, int pageSize,
        bool unreadOnly = false, CancellationToken ct = default)
    {
        var query = _db.Notifications
            .Where(n => n.RecipientUserId == userId && n.TenantId == tenantId);

        if (unreadOnly)
            query = query.Where(n => n.Status != NotificationStatus.Read);

        query = query.OrderByDescending(n => n.CreatedAt);
        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return Result<PagedList<NotificationDto>>.Success(
            new PagedList<NotificationDto>(items.Select(Map).ToList(), total, page, pageSize));
    }

    public async Task<Result<NotificationSummaryDto>> GetSummaryAsync(
        Guid userId, Guid tenantId, CancellationToken ct = default)
    {
        var unreadCount = await _db.Notifications
            .CountAsync(n =>
                n.RecipientUserId == userId &&
                n.TenantId == tenantId &&
                n.Status != NotificationStatus.Read, ct);

        var recent = await _db.Notifications
            .Where(n => n.RecipientUserId == userId && n.TenantId == tenantId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(10)
            .ToListAsync(ct);

        return Result<NotificationSummaryDto>.Success(
            new NotificationSummaryDto(unreadCount, recent.Select(Map)));
    }

    public async Task<Result> MarkReadAsync(
        Guid notificationId, Guid userId, Guid tenantId, CancellationToken ct = default)
    {
        var n = await _db.Notifications.FirstOrDefaultAsync(
            x => x.Id == notificationId && x.RecipientUserId == userId && x.TenantId == tenantId, ct);
        if (n is null) return Result.Failure("Notification not found.");
        n.MarkRead();
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> MarkAllReadAsync(
        Guid userId, Guid tenantId, CancellationToken ct = default)
    {
        var unread = await _db.Notifications
            .Where(n => n.RecipientUserId == userId &&
                        n.TenantId == tenantId &&
                        n.Status != NotificationStatus.Read)
            .ToListAsync(ct);

        foreach (var n in unread) n.MarkRead();
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    private static NotificationDto Map(Notification n) => new(
        n.Id, n.RecipientUserId,
        n.Type.ToString(), n.Channel.ToString(), n.Status.ToString(),
        n.Title, n.Body, n.ActionUrl, n.ReferenceId, n.ReferenceType,
        n.Status == NotificationStatus.Read, n.ReadAt, n.CreatedAt);
}
