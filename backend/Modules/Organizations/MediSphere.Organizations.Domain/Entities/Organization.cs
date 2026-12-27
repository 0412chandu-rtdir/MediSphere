using MediSphere.Domain;
using MediSphere.Organizations.Domain.Enums;

namespace MediSphere.Organizations.Domain.Entities;

/// <summary>
/// An Organization IS the tenant. Its Id is the TenantId used in all tenant-scoped entities.
/// </summary>
public class Organization : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Npi { get; private set; }
    public OrganizationType Type { get; private set; }
    public OrganizationStatus Status { get; private set; } = OrganizationStatus.Pending;
    public string? Phone { get; private set; }
    public string? Website { get; private set; }

    // Navigation
    public ICollection<OrganizationLocation> Locations { get; private set; } = new List<OrganizationLocation>();
    public ICollection<Department> Departments { get; private set; } = new List<Department>();

    protected Organization() { }

    public static Organization Create(string name, string slug, OrganizationType type, string? npi = null)
    {
        return new Organization
        {
            Id     = Guid.NewGuid(),
            Name   = name,
            Slug   = slug.ToLowerInvariant().Replace(" ", "-"),
            Type   = type,
            Npi    = npi,
            Status = OrganizationStatus.Pending,
        };
    }

    public void Approve()
    {
        Status = OrganizationStatus.Active;
        Touch();
    }

    public void Suspend()
    {
        Status = OrganizationStatus.Suspended;
        Touch();
    }

    public void UpdateProfile(string name, string? phone, string? website)
    {
        Name    = name;
        Phone   = phone;
        Website = website;
        Touch();
    }
}
