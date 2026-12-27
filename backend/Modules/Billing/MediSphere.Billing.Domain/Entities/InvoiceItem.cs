using MediSphere.Domain;

namespace MediSphere.Billing.Domain.Entities;

public class InvoiceItem : Entity
{
    public Guid InvoiceId      { get; private set; }
    public string Description  { get; private set; } = default!;
    public string? CptCode     { get; private set; }   // CPT billing code
    public decimal UnitPrice   { get; private set; }
    public int Quantity        { get; private set; }
    public decimal LineTotal   => UnitPrice * Quantity;

    private InvoiceItem() { }

    internal static InvoiceItem Create(Guid invoiceId, string description,
        string? cptCode, decimal unitPrice, int quantity) =>
        new()
        {
            Id          = Guid.NewGuid(),
            InvoiceId   = invoiceId,
            Description = description,
            CptCode     = cptCode,
            UnitPrice   = unitPrice,
            Quantity    = quantity,
            CreatedAt   = DateTime.UtcNow,
            UpdatedAt   = DateTime.UtcNow
        };
}
