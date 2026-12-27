namespace MediSphere.PatientPortal.Application.DTOs;

// ── Profile ───────────────────────────────────────────────────────────────────

public record PortalPatientProfile(
    Guid Id,
    string Mrn,
    string FullName,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    int Age,
    string Gender,
    string BloodType,
    string? Email,
    string? Phone,
    string? AddressLine1,
    string? City,
    string? State,
    string? ZipCode,
    IEnumerable<PortalAllergyItem> Allergies,
    IEnumerable<PortalContactItem> EmergencyContacts
);

public record PortalAllergyItem(string Substance, string Type, string Severity, string? Reaction);

public record PortalContactItem(string Name, string Relationship, string? Phone);

// ── Appointments ─────────────────────────────────────────────────────────────

public record PortalAppointmentItem(
    Guid Id,
    DateTime ScheduledStart,
    DateTime ScheduledEnd,
    string Type,
    string Status,
    string? ChiefComplaint,
    string ProviderName,
    string? ProviderSpecialization
);

// ── Encounters / EHR ─────────────────────────────────────────────────────────

public record PortalEncounterSummary(
    Guid Id,
    DateTime EncounterDate,
    string Type,
    string? ChiefComplaint,
    string ProviderName,
    bool IsSigned,
    int DiagnosisCount,
    int NoteCount
);

public record PortalEncounterDetail(
    Guid Id,
    DateTime EncounterDate,
    string Type,
    string ProviderName,
    string? ChiefComplaint,
    string? Assessment,
    string? Plan,
    bool IsSigned,
    DateTime? SignedAt,
    IEnumerable<PortalVital> Vitals,
    IEnumerable<PortalDiagnosis> Diagnoses,
    IEnumerable<PortalNote> Notes
);

public record PortalVital(string Type, decimal Value, string Unit, DateTime RecordedAt);

public record PortalDiagnosis(string Icd10Code, string Description, string Role, string Status);

public record PortalNote(string NoteType, string Content, DateTime CreatedAt);

// ── Prescriptions ─────────────────────────────────────────────────────────────

public record PortalPrescriptionItem(
    Guid Id,
    string Status,
    DateTime IssuedAt,
    DateTime? ExpiresAt,
    IEnumerable<PortalMedicationItem> Medications
);

public record PortalMedicationItem(
    string MedicationName,
    string GenericName,
    string Dosage,
    string Route,
    string Frequency,
    string Duration,
    int RefillsRemaining,
    string? Instructions
);

// ── Dashboard summary ─────────────────────────────────────────────────────────

public record PortalDashboard(
    PortalPatientProfile Profile,
    int UpcomingAppointments,
    int ActivePrescriptions,
    int RecentEncounters,
    IEnumerable<PortalAppointmentItem> NextAppointments,
    IEnumerable<PortalPrescriptionItem> ActiveRx
);
