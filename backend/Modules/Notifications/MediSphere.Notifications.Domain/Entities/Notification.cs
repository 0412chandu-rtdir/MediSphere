using MediSphere.Common;
using MediSphere.Domain;
using MediSphere.Notifications.Domain.Enums;

namespace MediSphere.Notifications.Domain.Entities;

/// <summary>
/// An in-app (and future email/SMS) notification for a user.
/// Tenant-scoped so a user in multiple orgs sees org-relevant notifications.
/// </summary>
public class Notification : Entity, ITenantEntity
{
    public Guid TenantId              { get; private set; }
    public Guid RecipientUserId       { get; private set; }
    public NotificationType Type      { get; private set; }
    public NotificationChannel Channel { get; private set; }
    public NotificationStatus Status  { get; private set; }

    public string Title               { get; private set; } = default!;
    public string Body                { get; private set; } = default!;
    public string? ActionUrl          { get; private set; }   // deep link in SPA
    public string? ReferenceId        { get; private set; }   // e.g. appointment id
    public string? ReferenceType      { get; private set; }   // e.g. "Appointment"

    public DateTime? SentAt           { get; private set; }
    public DateTime? ReadAt           { get; private set; }
    public string? FailureReason      { get; private set; }

    private Notification() { }

    public static Notification Create(
        Guid tenantId,
        Guid recipientUserId,
        NotificationType type,
        string title,
        string body,
        NotificationChannel channel = NotificationChannel.InApp,
        string? actionUrl = null,
        string? referenceId = null,
        string? referenceType = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(body);

        return new Notification
        {
            Id              = Guid.NewGuid(),
            TenantId        = tenantId,
            RecipientUserId = recipientUserId,
            Type            = type,
            Channel         = channel,
            Status          = NotificationStatus.Pending,
            Title           = title,
            Body            = body,
            ActionUrl       = actionUrl,
            ReferenceId     = referenceId,
            ReferenceType   = referenceType,
            CreatedAt       = DateTime.UtcNow,
            UpdatedAt       = DateTime.UtcNow
        };
    }

    public Result MarkSent()
    {
        if (Status != NotificationStatus.Pending)
            return Result.Failure("Notification already processed.");
        Status    = NotificationStatus.Sent;
        SentAt    = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result MarkRead()
    {
        if (Status == NotificationStatus.Read)
            return Result.Success();   // idempotent
        Status    = NotificationStatus.Read;
        ReadAt    = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result MarkFailed(string reason)
    {
        Status        = NotificationStatus.Failed;
        FailureReason = reason;
        UpdatedAt     = DateTime.UtcNow;
        return Result.Success();
    }
}
