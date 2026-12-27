using MediSphere.Domain;

namespace MediSphere.Laboratory.Domain.Entities;

public class LabOrderItem : Entity
{
    public Guid LabOrderId     { get; private set; }
    public Guid TestCatalogId  { get; private set; }
    public string TestCode     { get; private set; } = default!;
    public string TestName     { get; private set; } = default!;
    public decimal Price       { get; private set; }

    // Navigation to result (1:1 when result exists)
    public LabResult? Result   { get; private set; }

    private LabOrderItem() { }

    internal static LabOrderItem Create(Guid orderId, Guid catalogId, string code, string name, decimal price) =>
        new()
        {
            Id = Guid.NewGuid(), LabOrderId = orderId,
            TestCatalogId = catalogId, TestCode = code, TestName = name,
            Price = price, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
}
