using MediSphere.Domain;

namespace MediSphere.Patients.Domain.Entities;

/// <summary>External identifiers: SSN (last 4), insurance member ID, etc.</summary>
public class PatientIdentifier : Entity, ITenantEntity
{
    public Guid TenantId  { get; private set; }
    public Guid PatientId { get; private set; }
    public string System  { get; private set; } = default!;  // e.g. "SSN", "InsuranceMemberId"
    public string Value   { get; private set; } = default!;

    private PatientIdentifier() { }

    public static PatientIdentifier Create(Guid patientId, Guid tenantId, string system, string value)
        => new() { PatientId = patientId, TenantId = tenantId, System = system.Trim(), Value = value.Trim() };
}
