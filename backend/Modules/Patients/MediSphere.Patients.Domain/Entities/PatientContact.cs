using MediSphere.Domain;
using MediSphere.Patients.Domain.Enums;

namespace MediSphere.Patients.Domain.Entities;

public class PatientContact : Entity, ITenantEntity
{
    public Guid TenantId  { get; private set; }
    public Guid PatientId { get; private set; }
    public string Name    { get; private set; } = default!;
    public ContactRelationship Relationship { get; private set; }
    public string? Phone  { get; private set; }
    public string? Email  { get; private set; }
    public bool IsPrimary { get; private set; }

    private PatientContact() { }

    public static PatientContact Create(Guid patientId, Guid tenantId,
        string name, ContactRelationship relationship,
        string? phone, string? email, bool isPrimary)
    {
        return new PatientContact
        {
            PatientId    = patientId,
            TenantId     = tenantId,
            Name         = name.Trim(),
            Relationship = relationship,
            Phone        = phone?.Trim(),
            Email        = email?.Trim().ToLowerInvariant(),
            IsPrimary    = isPrimary,
        };
    }
}
