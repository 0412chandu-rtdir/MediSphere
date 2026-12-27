using MediSphere.Domain;

namespace MediSphere.Identity.Infrastructure.Entities;

public class Membership : Entity, ITenantEntity
{
    public Guid UserId { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid TenantId => OrganizationId;
    public string RoleName { get; set; } = string.Empty;
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
    public string? InvitationToken { get; set; }
    public DateTime? InvitedAt { get; set; }
    public DateTime? JoinedAt { get; set; }

    // Navigation
    public ApplicationUser? User { get; set; }

    public static Membership CreateActive(Guid userId, Guid organizationId, string roleName)
    {
        return new Membership
        {
            Id             = Guid.NewGuid(),
            UserId         = userId,
            OrganizationId = organizationId,
            RoleName       = roleName,
            Status         = MembershipStatus.Active,
            JoinedAt       = DateTime.UtcNow,
        };
    }

    public void Revoke() { Status = MembershipStatus.Revoked; Touch(); }
    public void Accept() { Status = MembershipStatus.Active; JoinedAt = DateTime.UtcNow; Touch(); }
}

public enum MembershipStatus { Pending, Active, Revoked }
