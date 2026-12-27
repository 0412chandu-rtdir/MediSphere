using MediSphere.Domain;
using MediSphere.Prescriptions.Domain.Enums;

namespace MediSphere.Prescriptions.Domain.Entities;

public class PrescriptionItem : Entity, ITenantEntity
{
    public Guid TenantId        { get; private set; }
    public Guid PrescriptionId  { get; private set; }

    public string MedicationName  { get; private set; } = default!;
    public string GenericName     { get; private set; } = default!;
    public string Dosage          { get; private set; } = default!;   // e.g. "500 mg"
    public RouteOfAdministration Route { get; private set; }
    public FrequencyUnit Frequency     { get; private set; }
    public int DurationValue           { get; private set; }
    public DurationUnit DurationUnit   { get; private set; }
    public int RefillsAllowed          { get; private set; }
    public int RefillsUsed             { get; private set; }
    public string? Instructions        { get; private set; }  // "Take with food"

    private PrescriptionItem() { }

    public static PrescriptionItem Create(
        Guid prescriptionId, Guid tenantId,
        string medicationName, string genericName,
        string dosage, RouteOfAdministration route,
        FrequencyUnit frequency, int durationValue, DurationUnit durationUnit,
        int refillsAllowed, string? instructions)
    {
        return new PrescriptionItem
        {
            PrescriptionId = prescriptionId,
            TenantId       = tenantId,
            MedicationName = medicationName.Trim(),
            GenericName    = genericName.Trim(),
            Dosage         = dosage.Trim(),
            Route          = route,
            Frequency      = frequency,
            DurationValue  = durationValue,
            DurationUnit   = durationUnit,
            RefillsAllowed = refillsAllowed,
            Instructions   = instructions?.Trim(),
        };
    }

    public void UseRefill()
    {
        if (RefillsUsed >= RefillsAllowed)
            throw new InvalidOperationException("No refills remaining.");
        RefillsUsed++;
        Touch();
    }

    public int RefillsRemaining => RefillsAllowed - RefillsUsed;
}
