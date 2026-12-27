using MediSphere.Common;
using MediSphere.Domain;
using MediSphere.Laboratory.Domain.Enums;

namespace MediSphere.Laboratory.Domain.Entities;

/// <summary>
/// A lab order placed by a provider for a patient.
/// One order can contain many order items (panel).
/// </summary>
public class LabOrder : AggregateRoot, ITenantEntity
{
    public Guid TenantId     { get; private set; }
    public Guid PatientId    { get; private set; }
    public Guid ProviderId   { get; private set; }
    public Guid? EncounterId { get; private set; }

    public string OrderNumber        { get; private set; } = default!;
    public LabOrderStatus Status     { get; private set; }
    public LabOrderPriority Priority { get; private set; }

    public DateTime OrderedAt        { get; private set; }
    public DateTime? CollectedAt     { get; private set; }
    public DateTime? CompletedAt     { get; private set; }
    public DateTime? CancelledAt     { get; private set; }
    public string? CancellationReason { get; private set; }
    public string? Notes             { get; private set; }

    private readonly List<LabOrderItem> _items = [];
    public IReadOnlyCollection<LabOrderItem> Items => _items.AsReadOnly();

    private LabOrder() { }

    public static LabOrder Create(
        Guid tenantId, Guid patientId, Guid providerId,
        LabOrderPriority priority = LabOrderPriority.Routine,
        Guid? encounterId = null, string? notes = null)
    {
        return new LabOrder
        {
            Id           = Guid.NewGuid(),
            TenantId     = tenantId,
            PatientId    = patientId,
            ProviderId   = providerId,
            EncounterId  = encounterId,
            Priority     = priority,
            Status       = LabOrderStatus.Ordered,
            OrderNumber  = $"LAB-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}",
            OrderedAt    = DateTime.UtcNow,
            Notes        = notes,
            CreatedAt    = DateTime.UtcNow,
            UpdatedAt    = DateTime.UtcNow
        };
    }

    public Result AddItem(Guid testCatalogId, string testCode, string testName, decimal price)
    {
        if (Status != LabOrderStatus.Ordered)
            return Result.Failure("Cannot add items to an order that is already in progress.");
        _items.Add(LabOrderItem.Create(Id, testCatalogId, testCode, testName, price));
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result MarkSampleCollected()
    {
        if (Status != LabOrderStatus.Ordered)
            return Result.Failure("Sample already collected or order is not in Ordered state.");
        Status      = LabOrderStatus.SampleCollected;
        CollectedAt = DateTime.UtcNow;
        UpdatedAt   = DateTime.UtcNow;
        return Result.Success();
    }

    public Result StartProcessing()
    {
        if (Status != LabOrderStatus.SampleCollected)
            return Result.Failure("Sample must be collected before processing starts.");
        Status    = LabOrderStatus.InProgress;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result Complete()
    {
        if (Status is not (LabOrderStatus.InProgress or LabOrderStatus.PartialResults))
            return Result.Failure("Order must be InProgress or PartialResults to complete.");
        Status      = LabOrderStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt   = DateTime.UtcNow;
        return Result.Success();
    }

    public Result Cancel(string reason)
    {
        if (Status == LabOrderStatus.Completed)
            return Result.Failure("Cannot cancel a completed order.");
        Status              = LabOrderStatus.Cancelled;
        CancellationReason  = reason;
        CancelledAt         = DateTime.UtcNow;
        UpdatedAt           = DateTime.UtcNow;
        return Result.Success();
    }
}
