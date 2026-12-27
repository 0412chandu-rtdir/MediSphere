using MediSphere.Providers.Domain.Enums;

namespace MediSphere.Providers.Application.DTOs;

// ── Requests ─────────────────────────────────────────────────────────────────

public record CreateProviderRequest(
    Guid UserId,
    Guid DepartmentId,
    string FirstName,
    string LastName,
    string? MiddleName,
    ProviderType Type,
    string? Npi,
    string? LicenseNumber,
    string? Specialization,
    string? SubSpecialization,
    string? Bio
);

public record UpdateProviderRequest(
    string FirstName,
    string LastName,
    string? MiddleName,
    string? Npi,
    string? LicenseNumber,
    string? Specialization,
    string? SubSpecialization,
    string? Bio
);

public record AddScheduleRequest(
    System.DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int SlotDurationMinutes
);

// ── Responses ─────────────────────────────────────────────────────────────────

public record ProviderSummary(
    Guid Id,
    string FullName,
    string FirstName,
    string LastName,
    string? Specialization,
    string Type,
    string Status,
    string? Npi,
    Guid DepartmentId,
    DateTime CreatedAt
);

public record ProviderDetail(
    Guid Id,
    Guid UserId,
    Guid DepartmentId,
    string FirstName,
    string LastName,
    string? MiddleName,
    string FullName,
    string Type,
    string Status,
    string? Npi,
    string? LicenseNumber,
    string? Specialization,
    string? SubSpecialization,
    string? Bio,
    IEnumerable<ScheduleResponse> Schedules,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record ScheduleResponse(
    Guid Id,
    string DayOfWeek,
    string StartTime,
    string EndTime,
    int SlotDurationMinutes,
    bool IsActive
);

public record AvailableSlot(DateTime Start, DateTime End);
