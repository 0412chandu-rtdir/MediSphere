using MediSphere.Laboratory.Domain.Enums;

namespace MediSphere.Laboratory.Application.DTOs;

// ── Requests ─────────────────────────────────────────────────────────────────

public record PlaceLabOrderRequest(
    Guid PatientId,
    Guid ProviderId,
    LabOrderPriority Priority,
    Guid? EncounterId,
    string? Notes,
    IEnumerable<Guid> TestCatalogIds  // which tests to include
);

public record RecordResultRequest(
    Guid LabOrderItemId,
    string Value,
    string? Unit,
    string? ReferenceRange,
    LabResultInterpretation Interpretation,
    string? Notes
);

public record CorrectResultRequest(string NewValue, string? Notes);

// ── Responses ────────────────────────────────────────────────────────────────

public record LabTestCatalogDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string SampleType,
    string? Unit,
    decimal? ReferenceMin,
    decimal? ReferenceMax,
    decimal Price,
    bool IsActive
);

public record LabResultDto(
    Guid Id,
    Guid LabOrderItemId,
    string Status,
    string Interpretation,
    string? Value,
    decimal? NumericValue,
    string? Unit,
    string? ReferenceRange,
    string? Notes,
    Guid? VerifiedByProviderId,
    DateTime? VerifiedAt,
    DateTime? ReportedAt
);

public record LabOrderItemDto(
    Guid Id,
    Guid TestCatalogId,
    string TestCode,
    string TestName,
    decimal Price,
    LabResultDto? Result
);

public record LabOrderSummary(
    Guid Id,
    Guid PatientId,
    string PatientName,
    Guid ProviderId,
    string ProviderName,
    string OrderNumber,
    string Status,
    string Priority,
    DateTime OrderedAt,
    DateTime? CollectedAt,
    DateTime? CompletedAt,
    int ItemCount
);

public record LabOrderDetail(
    Guid Id,
    Guid TenantId,
    Guid PatientId,
    string PatientName,
    string PatientMrn,
    Guid ProviderId,
    string ProviderName,
    Guid? EncounterId,
    string OrderNumber,
    string Status,
    string Priority,
    string? Notes,
    DateTime OrderedAt,
    DateTime? CollectedAt,
    DateTime? CompletedAt,
    DateTime? CancelledAt,
    string? CancellationReason,
    IEnumerable<LabOrderItemDto> Items,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
