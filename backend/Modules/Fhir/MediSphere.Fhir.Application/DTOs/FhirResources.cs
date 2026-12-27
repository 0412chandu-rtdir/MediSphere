namespace MediSphere.Fhir.Application.DTOs;

// ── Shared FHIR primitives ───────────────────────────────────────────────────

public record FhirCoding(string System, string Code, string? Display = null);
public record FhirCodeableConcept(IEnumerable<FhirCoding> Coding, string? Text = null);
public record FhirIdentifier(string System, string Value, string? Use = null);
public record FhirHumanName(string Use, string? Family, IEnumerable<string>? Given = null);
public record FhirContactPoint(string System, string Value, string Use);
public record FhirAddress(string? Line, string? City, string? State, string? PostalCode, string Country = "US");
public record FhirReference(string Reference, string? Display = null);
public record FhirPeriod(string? Start, string? End);
public record FhirMeta(string VersionId, string LastUpdated, IEnumerable<string>? Profile = null);

// ── FHIR R4 Resources ────────────────────────────────────────────────────────

/// <summary>FHIR R4 Patient resource.</summary>
public record FhirPatient(
    string ResourceType,
    string Id,
    FhirMeta Meta,
    IEnumerable<FhirIdentifier> Identifier,
    bool Active,
    IEnumerable<FhirHumanName> Name,
    IEnumerable<FhirContactPoint>? Telecom,
    string? Gender,
    string? BirthDate,
    IEnumerable<FhirAddress>? Address,
    FhirCodeableConcept? MaritalStatus
);

/// <summary>FHIR R4 Practitioner resource.</summary>
public record FhirPractitioner(
    string ResourceType,
    string Id,
    FhirMeta Meta,
    IEnumerable<FhirIdentifier> Identifier,
    bool Active,
    IEnumerable<FhirHumanName> Name,
    IEnumerable<FhirContactPoint>? Telecom,
    IEnumerable<FhirCodeableConcept>? Qualification
);

/// <summary>FHIR R4 Appointment resource.</summary>
public record FhirAppointment(
    string ResourceType,
    string Id,
    FhirMeta Meta,
    string Status,
    FhirCodeableConcept? AppointmentType,
    string? Description,
    string? Start,
    string? End,
    int? MinutesDuration,
    IEnumerable<FhirAppointmentParticipant> Participant
);

public record FhirAppointmentParticipant(
    FhirReference Actor,
    string Required,
    string Status
);

/// <summary>FHIR R4 Encounter resource.</summary>
public record FhirEncounter(
    string ResourceType,
    string Id,
    FhirMeta Meta,
    string Status,
    FhirCoding Class,
    IEnumerable<FhirCodeableConcept>? Type,
    FhirReference Subject,
    IEnumerable<FhirEncounterParticipant>? Participant,
    FhirPeriod? Period,
    IEnumerable<FhirCodeableConcept>? ReasonCode
);

public record FhirEncounterParticipant(
    IEnumerable<FhirCodeableConcept>? Type,
    FhirReference Individual
);
