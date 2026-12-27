using MediSphere.Domain;

namespace MediSphere.ClinicalRecords.Domain.Entities;

public class TreatmentPlan : Entity, ITenantEntity
{
    public Guid TenantId      { get; private set; }
    public Guid EncounterId   { get; private set; }
    public string Description { get; private set; } = default!;
    public Guid AuthorId      { get; private set; }
    public bool IsCompleted   { get; private set; }

    private TreatmentPlan() { }

    public static TreatmentPlan Create(Guid encounterId, Guid tenantId, string description, Guid authorId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        return new TreatmentPlan
        {
            EncounterId = encounterId,
            TenantId    = tenantId,
            Description = description.Trim(),
            AuthorId    = authorId,
        };
    }

    public void Complete() { IsCompleted = true; Touch(); }
}
