using MediSphere.Domain;
using MediSphere.Prescriptions.Domain.Enums;

namespace MediSphere.Prescriptions.Domain.Entities;

/// <summary>
/// A prescription is written by a provider for a patient during (or after) an encounter.
/// It contains one or more PrescriptionItems (medications).
/// </summary>
public class Prescription : Entity, ITenantEntity
{
    public Guid TenantId       { get; private set; }
    public Guid PatientId      { get; private set; }
    public Guid ProviderId     { get; private set; }
    public Guid? EncounterId   { get; private set; }

    public PrescriptionStatus Status { get; private set; } = PrescriptionStatus.Draft;
    public string? Notes             { get; private set; }
    public DateTime IssuedAt         { get; private set; }
    public DateTime? ExpiresAt       { get; private set; }

    // ── Items ─────────────────────────────────────────────────────────────────
    private readonly List<PrescriptionItem> _items = new();
    public IReadOnlyList<PrescriptionItem> Items => _items.AsReadOnly();

    private Prescription() { }

    public static Prescription Create(
        Guid tenantId, Guid patientId, Guid providerId,
        Guid? encounterId = null, string? notes = null)
    {
        return new Prescription
        {
            TenantId    = tenantId,
            PatientId   = patientId,
            ProviderId  = providerId,
            EncounterId = encounterId,
            Notes       = notes?.Trim(),
            IssuedAt    = DateTime.UtcNow,
            ExpiresAt   = DateTime.UtcNow.AddMonths(12),
        };
    }

    public PrescriptionItem AddItem(
        string medicationName, string genericName,
        string dosage, RouteOfAdministration route,
        FrequencyUnit frequency, int durationValue, DurationUnit durationUnit,
        int refillsAllowed, string? instructions = null)
    {
        if (Status == PrescriptionStatus.Cancelled)
            throw new InvalidOperationException("Cannot add items to a cancelled prescription.");

        var item = PrescriptionItem.Create(
            Id, TenantId, medicationName, genericName,
            dosage, route, frequency, durationValue, durationUnit,
            refillsAllowed, instructions);

        _items.Add(item);
        Touch();
        return item;
    }

    public void Activate()
    {
        if (!_items.Any())
            throw new InvalidOperationException("Cannot activate a prescription with no items.");
        Status = PrescriptionStatus.Active;
        Touch();
    }

    public void Cancel(string? reason = null)
    {
        if (Status == PrescriptionStatus.Dispensed)
            throw new InvalidOperationException("Cannot cancel a dispensed prescription.");
        Status = PrescriptionStatus.Cancelled;
        Notes  = reason is not null ? $"{Notes}\n[Cancelled] {reason}".Trim() : Notes;
        Touch();
    }

    public void MarkDispensed()
    {
        Status = PrescriptionStatus.Dispensed;
        Touch();
    }

    public void MarkCompleted()
    {
        Status = PrescriptionStatus.Completed;
        Touch();
    }

    public void MarkExpired()
    {
        Status = PrescriptionStatus.Expired;
        Touch();
    }
}
