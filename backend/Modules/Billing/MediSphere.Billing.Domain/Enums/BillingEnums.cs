namespace MediSphere.Billing.Domain.Enums;

public enum InvoiceStatus
{
    Draft,
    Issued,
    PartiallyPaid,
    Paid,
    Overdue,
    Cancelled,
    Void
}

public enum PaymentMethod
{
    Cash,
    CreditCard,
    DebitCard,
    Check,
    BankTransfer,
    Insurance,
    Other
}

public enum ClaimStatus
{
    NotSubmitted,
    Submitted,
    Acknowledged,
    Pending,
    Approved,
    PartiallyApproved,
    Denied,
    Appealed,
    Closed
}

public enum InsurancePolicyType
{
    Primary,
    Secondary,
    Tertiary
}
