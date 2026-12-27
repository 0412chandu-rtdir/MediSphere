using MediSphere.ClinicalRecords.Domain.Enums;

namespace MediSphere.ClinicalRecords.Application.DTOs;

// ── Requests ─────────────────────────────────────────────────────────────────

public record CreateEncounterRequest(
    Guid PatientId,
    Guid ProviderId,
    EncounterType Type,
    DateTime EncounterDate,
    Guid? AppointmentId
);

public record UpdateNarrativeRequest(
    string? ChiefComplaint,
    string? Hpi,
    string? ReviewOfSystems,
    string? PhysicalExamination,
    string? Assessment,
    string? Plan
);

public record RecordVitalRequest(
    VitalType Type,
    decimal Value,
    string Unit
);

public record AddDiagnosisRequest(
    string Icd10Code,
    string Description,
    DiagnosisRole Role,
    DiagnosisStatus Status,
    string? Notes
);

public record AddNoteRequest(
    NoteType NoteType,
    string Content
);

public record AddTreatmentPlanRequest(
    string Description
);

public record AmendEncounterRequest(
    string Reason
);

// ── Responses ─────────────────────────────────────────────────────────────────

public record EncounterSummary(
    Guid Id,
    Guid PatientId,
    Guid ProviderId,
    string Type,
    string Status,
    DateTime EncounterDate,
    string? ChiefComplaint,
    bool IsSigned,
    DateTime? SignedAt,
    DateTime CreatedAt
);

public record EncounterDetail(
    Guid Id,
    Guid TenantId,
    Guid PatientId,
    Guid ProviderId,
    Guid? AppointmentId,
    string Type,
    string Status,
    DateTime EncounterDate,
    string? ChiefComplaint,
    string? Hpi,
    string? ReviewOfSystems,
    string? PhysicalExamination,
    string? Assessment,
    string? Plan,
    bool IsSigned,
    Guid? SignedById,
    DateTime? SignedAt,
    Guid? AmendedFromId,
    IEnumerable<VitalResponse> Vitals,
    IEnumerable<DiagnosisResponse> Diagnoses,
    IEnumerable<NoteResponse> Notes,
    IEnumerable<TreatmentPlanResponse> TreatmentPlans,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record VitalResponse(Guid Id, string Type, decimal Value, string Unit, Guid RecordedById, DateTime RecordedAt);

public record DiagnosisResponse(Guid Id, string Icd10Code, string Description, string Role, string Status, string? Notes);

public record NoteResponse(Guid Id, string NoteType, string Content, Guid AuthorId, DateTime CreatedAt);

public record TreatmentPlanResponse(Guid Id, string Description, Guid AuthorId, bool IsCompleted, DateTime CreatedAt);
