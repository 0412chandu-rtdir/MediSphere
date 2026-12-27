using MediSphere.Billing.Domain.Enums;
using MediSphere.Common;
using MediSphere.Domain;

namespace MediSphere.Billing.Domain.Entities;

public class InsurancePolicy : Entity, ITenantEntity
{
    public Guid TenantId             { get; private set; }
    public Guid PatientId            { get; private set; }
    public InsurancePolicyType Type  { get; private set; }

    public string PayerName          { get; private set; } = default!;
    public string PolicyNumber       { get; private set; } = default!;
    public string GroupNumber        { get; private set; } = default!;
    public string SubscriberName     { get; private set; } = default!;
    public DateOnly EffectiveDate    { get; private set; }
    public DateOnly? ExpirationDate  { get; private set; }
    public bool IsActive             { get; private set; } = true;

    private InsurancePolicy() { }

    public static InsurancePolicy Create(
        Guid tenantId, Guid patientId, InsurancePolicyType type,
        string payerName, string policyNumber, string groupNumber,
        string subscriberName, DateOnly effectiveDate, DateOnly? expirationDate = null) =>
        new()
        {
            Id             = Guid.NewGuid(),
            TenantId       = tenantId,
            PatientId      = patientId,
            Type           = type,
            PayerName      = payerName,
            PolicyNumber   = policyNumber,
            GroupNumber    = groupNumber,
            SubscriberName = subscriberName,
            EffectiveDate  = effectiveDate,
            ExpirationDate = expirationDate,
            CreatedAt      = DateTime.UtcNow,
            UpdatedAt      = DateTime.UtcNow
        };

    public void Deactivate() { IsActive = false; UpdatedAt = DateTime.UtcNow; }
}
