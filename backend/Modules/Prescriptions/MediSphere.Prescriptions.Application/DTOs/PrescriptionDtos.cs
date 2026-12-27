using MediSphere.Prescriptions.Domain.Enums;

namespace MediSphere.Prescriptions.Application.DTOs;

// ── Requests ─────────────────────────────────────────────────────────────────

public record CreatePrescriptionRequest(
    Guid PatientId,
    Guid? EncounterId,
    string? Notes,
    IEnumerable<PrescriptionItemRequest> Items
);

public record PrescriptionItemRequest(
    string MedicationName,
    string GenericName,
    string Dosage,
    RouteOfAdministration Route,
    FrequencyUnit Frequency,
    int DurationValue,
    DurationUnit DurationUnit,
    int RefillsAllowed,
    string? Instructions
);

public record AddItemRequest(
    string MedicationName,
    string GenericName,
    string Dosage,
    RouteOfAdministration Route,
    FrequencyUnit Frequency,
    int DurationValue,
    DurationUnit DurationUnit,
    int RefillsAllowed,
    string? Instructions
);

public record CancelPrescriptionRequest(string? Reason);

// ── Responses ─────────────────────────────────────────────────────────────────

public record PrescriptionSummary(
    Guid Id,
    Guid PatientId,
    Guid ProviderId,
    Guid? EncounterId,
    string Status,
    int ItemCount,
    DateTime IssuedAt,
    DateTime? ExpiresAt,
    DateTime CreatedAt
);

public record PrescriptionDetail(
    Guid Id,
    Guid TenantId,
    Guid PatientId,
    Guid ProviderId,
    Guid? EncounterId,
    string Status,
    string? Notes,
    DateTime IssuedAt,
    DateTime? ExpiresAt,
    IEnumerable<PrescriptionItemResponse> Items,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record PrescriptionItemResponse(
    Guid Id,
    string MedicationName,
    string GenericName,
    string Dosage,
    string Route,
    string Frequency,
    int DurationValue,
    string DurationUnit,
    int RefillsAllowed,
    int RefillsUsed,
    int RefillsRemaining,
    string? Instructions
);
