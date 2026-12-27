using MediSphere.Notifications.Domain.Enums;

namespace MediSphere.Notifications.Application.DTOs;

public record SendNotificationRequest(
    Guid TenantId,
    Guid RecipientUserId,
    NotificationType Type,
    string Title,
    string Body,
    NotificationChannel Channel = NotificationChannel.InApp,
    string? ActionUrl = null,
    string? ReferenceId = null,
    string? ReferenceType = null
);

public record NotificationDto(
    Guid Id,
    Guid RecipientUserId,
    string Type,
    string Channel,
    string Status,
    string Title,
    string Body,
    string? ActionUrl,
    string? ReferenceId,
    string? ReferenceType,
    bool IsRead,
    DateTime? ReadAt,
    DateTime CreatedAt
);

public record NotificationSummaryDto(
    int TotalUnread,
    IEnumerable<NotificationDto> Recent
);
