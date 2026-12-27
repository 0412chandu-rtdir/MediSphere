using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using MediSphere.Identity.Application.Services;
using MediSphere.Identity.Infrastructure.Entities;

namespace MediSphere.Identity.Infrastructure.Services;

/// <summary>
/// Resolves the current user's identity from the HTTP context's JWT claims.
/// Registered as Scoped — one instance per request.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    public Guid UserId
    {
        get
        {
            var value = Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? Principal?.FindFirstValue("sub");
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }

    public Guid TenantId
    {
        get
        {
            var value = Principal?.FindFirstValue("org_id");
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }

    public string? Email => Principal?.FindFirstValue(ClaimTypes.Email)
                         ?? Principal?.FindFirstValue("email");

    public IReadOnlyList<string> Roles =>
        Principal?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
        ?? new List<string>();

    public bool IsSuperAdmin => Roles.Contains(ApplicationRole.Names.SuperAdmin);
}
