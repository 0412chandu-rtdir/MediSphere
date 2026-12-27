using MediSphere.Appointments.Domain.Enums;

namespace MediSphere.Appointments.Application.DTOs;

// ── Requests ─────────────────────────────────────────────────────────────────

public record BookAppointmentRequest(
    Guid PatientId,
    Guid ProviderId,
    Guid LocationId,
    DateTime ScheduledStart,
    DateTime ScheduledEnd,
    AppointmentType Type,
    string? ChiefComplaint
);

public record RescheduleRequest(
    DateTime NewStart,
    DateTime NewEnd
);

public record CancelRequest(
    CancellationReason Reason,
    string? Note
);

// ── Responses ─────────────────────────────────────────────────────────────────

public record AppointmentSummary(
    Guid Id,
    Guid PatientId,
    string PatientName,
    Guid ProviderId,
    string ProviderName,
    DateTime ScheduledStart,
    DateTime ScheduledEnd,
    string Type,
    string Status,
    string? ChiefComplaint,
    DateTime CreatedAt
);

public record AppointmentDetail(
    Guid Id,
    Guid TenantId,
    Guid PatientId,
    string PatientName,
    string PatientMrn,
    Guid ProviderId,
    string ProviderName,
    string? ProviderSpecialization,
    Guid LocationId,
    DateTime ScheduledStart,
    DateTime ScheduledEnd,
    string Type,
    string Status,
    string? ChiefComplaint,
    string? Notes,
    DateTime? CheckedInAt,
    string? CancellationReason,
    string? CancellationNote,
    DateTime? CancelledAt,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
