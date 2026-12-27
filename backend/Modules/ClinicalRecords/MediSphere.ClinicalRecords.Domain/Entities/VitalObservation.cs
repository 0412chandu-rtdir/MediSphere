using MediSphere.ClinicalRecords.Domain.Enums;
using MediSphere.Domain;

namespace MediSphere.ClinicalRecords.Domain.Entities;

public class VitalObservation : Entity, ITenantEntity
{
    public Guid TenantId     { get; private set; }
    public Guid EncounterId  { get; private set; }
    public VitalType Type    { get; private set; }
    public decimal Value     { get; private set; }
    public string Unit       { get; private set; } = default!;
    public Guid RecordedById { get; private set; }
    public DateTime RecordedAt { get; private set; }

    private VitalObservation() { }

    public static VitalObservation Create(
        Guid encounterId, Guid tenantId,
        VitalType type, decimal value, string unit, Guid recordedBy)
    {
        return new VitalObservation
        {
            EncounterId  = encounterId,
            TenantId     = tenantId,
            Type         = type,
            Value        = value,
            Unit         = unit.Trim(),
            RecordedById = recordedBy,
            RecordedAt   = DateTime.UtcNow,
        };
    }
}
