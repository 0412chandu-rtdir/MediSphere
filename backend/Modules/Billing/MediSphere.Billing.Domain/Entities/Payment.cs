using MediSphere.Billing.Domain.Enums;
using MediSphere.Domain;

namespace MediSphere.Billing.Domain.Entities;

public class Payment : Entity
{
    public Guid InvoiceId        { get; private set; }
    public decimal Amount        { get; private set; }
    public PaymentMethod Method  { get; private set; }
    public string? Reference     { get; private set; }   // check number, card last 4, etc.
    public DateTime PaidAt       { get; private set; }

    private Payment() { }

    internal static Payment Create(Guid invoiceId, decimal amount,
        PaymentMethod method, string? reference) =>
        new()
        {
            Id        = Guid.NewGuid(),
            InvoiceId = invoiceId,
            Amount    = amount,
            Method    = method,
            Reference = reference,
            PaidAt    = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
}
