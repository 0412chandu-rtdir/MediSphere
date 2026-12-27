using MediSphere.Domain;
using MediSphere.Patients.Domain.Enums;

namespace MediSphere.Patients.Domain.Entities;

public class PatientAllergy : Entity, ITenantEntity
{
    public Guid TenantId   { get; private set; }
    public Guid PatientId  { get; private set; }
    public string Substance  { get; private set; } = default!;
    public AllergyType Type  { get; private set; }
    public AllergySeverity Severity { get; private set; }
    public string? Reaction  { get; private set; }
    public bool IsActive     { get; private set; } = true;

    private PatientAllergy() { }

    public static PatientAllergy Create(Guid patientId, Guid tenantId,
        string substance, AllergyType type, AllergySeverity severity, string? reaction)
    {
        return new PatientAllergy
        {
            PatientId = patientId,
            TenantId  = tenantId,
            Substance = substance.Trim(),
            Type      = type,
            Severity  = severity,
            Reaction  = reaction?.Trim(),
        };
    }

    public void Deactivate() { IsActive = false; Touch(); }
}
