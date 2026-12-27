using MediSphere.Domain;

namespace MediSphere.Organizations.Domain.Entities;

public class OrganizationLocation : Entity, ITenantEntity
{
    public Guid TenantId => OrganizationId;
    public Guid OrganizationId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string ZipCode { get; private set; } = string.Empty;
    public bool IsDefault { get; private set; }

    protected OrganizationLocation() { }

    public static OrganizationLocation Create(
        Guid organizationId, string name, string address,
        string city, string state, string zipCode, bool isDefault = false)
    {
        return new OrganizationLocation
        {
            Id             = Guid.NewGuid(),
            OrganizationId = organizationId,
            Name           = name,
            Address        = address,
            City           = city,
            State          = state,
            ZipCode        = zipCode,
            IsDefault      = isDefault,
        };
    }
}
