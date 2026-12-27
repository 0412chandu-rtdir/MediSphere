using Microsoft.AspNetCore.Identity;
using MediSphere.Identity.Domain.Enums;
using MediSphere.Identity.Infrastructure.Entities;

namespace MediSphere.Identity.Infrastructure.Entities;

/// <summary>
/// The core user entity. Extends ASP.NET Core Identity's IdentityUser&lt;Guid&gt;.
/// Lives in Infrastructure because it depends on ASP.NET Core Identity.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserStatus Status { get; set; } = UserStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();

    public string FullName => $"{FirstName} {LastName}".Trim();

    public static ApplicationUser Create(string email, string firstName, string lastName)
    {
        return new ApplicationUser
        {
            Id               = Guid.NewGuid(),
            UserName         = email.ToLowerInvariant(),
            Email            = email.ToLowerInvariant(),
            NormalizedEmail  = email.ToUpperInvariant(),
            NormalizedUserName = email.ToUpperInvariant(),
            FirstName        = firstName,
            LastName         = lastName,
            Status           = UserStatus.Active,
            CreatedAt        = DateTime.UtcNow,
            UpdatedAt        = DateTime.UtcNow,
        };
    }

    public void Deactivate() { Status = UserStatus.Inactive; UpdatedAt = DateTime.UtcNow; }
    public void Activate()   { Status = UserStatus.Active;   UpdatedAt = DateTime.UtcNow; }
}
