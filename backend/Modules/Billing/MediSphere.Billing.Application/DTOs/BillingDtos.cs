using MediSphere.Billing.Domain.Enums;

namespace MediSphere.Billing.Application.DTOs;

// ── Requests ──────────────────────────────────────────────────────────────────

public record CreateInvoiceRequest(
    Guid PatientId,
    Guid? EncounterId,
    Guid? AppointmentId,
    int DueDays,
    string? Notes,
    IEnumerable<InvoiceLineItemRequest> Items
);

public record InvoiceLineItemRequest(
    string Description,
    string? CptCode,
    decimal UnitPrice,
    int Quantity
);

public record RecordPaymentRequest(
    decimal Amount,
    PaymentMethod Method,
    string? Reference
);

public record AddInsurancePolicyRequest(
    Guid PatientId,
    InsurancePolicyType Type,
    string PayerName,
    string PolicyNumber,
    string GroupNumber,
    string SubscriberName,
    DateOnly EffectiveDate,
    DateOnly? ExpirationDate
);

// ── Responses ─────────────────────────────────────────────────────────────────

public record InvoiceItemDto(
    Guid Id,
    string Description,
    string? CptCode,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal
);

public record PaymentDto(
    Guid Id,
    Guid InvoiceId,
    decimal Amount,
    string Method,
    string? Reference,
    DateTime PaidAt
);

public record InvoiceSummary(
    Guid Id,
    Guid PatientId,
    string PatientName,
    string InvoiceNumber,
    string Status,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal BalanceDue,
    DateTime IssuedAt,
    DateTime DueDate
);

public record InvoiceDetail(
    Guid Id,
    Guid TenantId,
    Guid PatientId,
    string PatientName,
    Guid? EncounterId,
    Guid? AppointmentId,
    string InvoiceNumber,
    string Status,
    decimal SubTotal,
    decimal TaxAmount,
    decimal DiscountAmount,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal BalanceDue,
    DateTime IssuedAt,
    DateTime DueDate,
    DateTime? PaidAt,
    string? Notes,
    IEnumerable<InvoiceItemDto> Items,
    IEnumerable<PaymentDto> Payments,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record InsurancePolicyDto(
    Guid Id,
    Guid PatientId,
    string Type,
    string PayerName,
    string PolicyNumber,
    string GroupNumber,
    string SubscriberName,
    DateOnly EffectiveDate,
    DateOnly? ExpirationDate,
    bool IsActive
);
