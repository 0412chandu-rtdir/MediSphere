using MediSphere.Domain;

namespace MediSphere.Organizations.Domain.Entities;

public class Department : Entity, ITenantEntity
{
    public Guid TenantId => OrganizationId;
    public Guid OrganizationId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;

    protected Department() { }

    public static Department Create(Guid organizationId, string name, string code)
    {
        return new Department
        {
            Id             = Guid.NewGuid(),
            OrganizationId = organizationId,
            Name           = name,
            Code           = code.ToUpperInvariant(),
        };
    }
}
