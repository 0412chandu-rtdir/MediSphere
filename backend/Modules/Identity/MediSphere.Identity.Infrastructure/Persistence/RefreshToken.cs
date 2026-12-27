using MediSphere.Identity.Infrastructure.Entities;

namespace MediSphere.Identity.Infrastructure.Persistence;

public class RefreshToken
{
    public Guid Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public Guid? OrganizationId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    // Navigation
    public ApplicationUser? User { get; set; }

    public void Revoke()
    {
        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
    }
}
