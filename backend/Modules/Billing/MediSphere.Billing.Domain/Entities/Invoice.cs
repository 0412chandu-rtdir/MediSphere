using MediSphere.Billing.Domain.Enums;
using MediSphere.Common;
using MediSphere.Domain;

namespace MediSphere.Billing.Domain.Entities;

/// <summary>Invoice issued to a patient for services rendered.</summary>
public class Invoice : AggregateRoot, ITenantEntity
{
    public Guid TenantId     { get; private set; }
    public Guid PatientId    { get; private set; }
    public Guid? EncounterId { get; private set; }
    public Guid? AppointmentId { get; private set; }

    public string InvoiceNumber  { get; private set; } = default!;
    public InvoiceStatus Status  { get; private set; }

    public decimal SubTotal      { get; private set; }
    public decimal TaxAmount     { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TotalAmount   { get; private set; }
    public decimal PaidAmount    { get; private set; }
    public decimal BalanceDue    => TotalAmount - PaidAmount;

    public DateTime IssuedAt     { get; private set; }
    public DateTime DueDate      { get; private set; }
    public DateTime? PaidAt      { get; private set; }
    public string? Notes         { get; private set; }

    private readonly List<InvoiceItem> _items = [];
    public IReadOnlyCollection<InvoiceItem> Items => _items.AsReadOnly();

    private readonly List<Payment> _payments = [];
    public IReadOnlyCollection<Payment> Payments => _payments.AsReadOnly();

    private Invoice() { }

    public static Invoice Create(
        Guid tenantId, Guid patientId,
        Guid? encounterId = null, Guid? appointmentId = null,
        int dueDays = 30, string? notes = null)
    {
        var now = DateTime.UtcNow;
        return new Invoice
        {
            Id              = Guid.NewGuid(),
            TenantId        = tenantId,
            PatientId       = patientId,
            EncounterId     = encounterId,
            AppointmentId   = appointmentId,
            InvoiceNumber   = $"INV-{now:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}",
            Status          = InvoiceStatus.Draft,
            IssuedAt        = now,
            DueDate         = now.AddDays(dueDays),
            Notes           = notes,
            CreatedAt       = now,
            UpdatedAt       = now
        };
    }

    public Result AddItem(string description, string? cptCode, decimal unitPrice, int quantity = 1)
    {
        if (Status != InvoiceStatus.Draft)
            return Result.Failure("Cannot modify a non-draft invoice.");
        var item = InvoiceItem.Create(Id, description, cptCode, unitPrice, quantity);
        _items.Add(item);
        RecalculateTotals();
        return Result.Success();
    }

    public Result Issue()
    {
        if (Status != InvoiceStatus.Draft)
            return Result.Failure("Invoice is not in Draft state.");
        if (!_items.Any())
            return Result.Failure("Invoice must have at least one line item.");
        Status    = InvoiceStatus.Issued;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result RecordPayment(decimal amount, PaymentMethod method, string? reference = null)
    {
        if (Status is InvoiceStatus.Paid or InvoiceStatus.Void or InvoiceStatus.Cancelled)
            return Result.Failure("Cannot record payment on a closed invoice.");
        if (amount <= 0)
            return Result.Failure("Payment amount must be positive.");

        var payment = Payment.Create(Id, amount, method, reference);
        _payments.Add(payment);
        PaidAmount += amount;

        Status = PaidAmount >= TotalAmount
            ? InvoiceStatus.Paid
            : InvoiceStatus.PartiallyPaid;

        if (Status == InvoiceStatus.Paid) PaidAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result Cancel(string? reason)
    {
        if (Status is InvoiceStatus.Paid or InvoiceStatus.Void)
            return Result.Failure("Cannot cancel a paid or void invoice.");
        Status    = InvoiceStatus.Cancelled;
        Notes     = reason;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    private void RecalculateTotals()
    {
        SubTotal    = _items.Sum(i => i.LineTotal);
        TotalAmount = SubTotal + TaxAmount - DiscountAmount;
        UpdatedAt   = DateTime.UtcNow;
    }
}
