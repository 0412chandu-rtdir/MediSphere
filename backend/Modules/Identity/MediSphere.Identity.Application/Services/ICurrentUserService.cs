namespace MediSphere.Identity.Application.Services;

/// <summary>
/// Provides the authenticated user's identity and tenant context to any layer.
/// Resolved from JWT claims by the Infrastructure layer.
/// </summary>
public interface ICurrentUserService
{
    Guid UserId { get; }
    Guid TenantId { get; }
    string? Email { get; }
    IReadOnlyList<string> Roles { get; }
    bool IsAuthenticated { get; }
    bool IsSuperAdmin { get; }
}
