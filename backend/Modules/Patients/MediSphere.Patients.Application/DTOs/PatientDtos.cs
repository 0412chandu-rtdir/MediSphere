using MediSphere.Patients.Domain.Enums;

namespace MediSphere.Patients.Application.DTOs;

// ── Requests ─────────────────────────────────────────────────────────────────

public record RegisterPatientRequest(
    string FirstName,
    string LastName,
    string? MiddleName,
    DateOnly DateOfBirth,
    Gender Gender,
    string? Email,
    string? Phone,
    string? AddressLine1,
    string? AddressLine2,
    string? City,
    string? State,
    string? ZipCode,
    BloodType? BloodType,
    MaritalStatus? MaritalStatus
);

public record UpdatePatientRequest(
    string FirstName,
    string LastName,
    string? MiddleName,
    DateOnly DateOfBirth,
    Gender Gender,
    MaritalStatus MaritalStatus,
    BloodType BloodType,
    string? Email,
    string? Phone,
    string? AddressLine1,
    string? AddressLine2,
    string? City,
    string? State,
    string? ZipCode
);

public record AddAllergyRequest(
    string Substance,
    AllergyType Type,
    AllergySeverity Severity,
    string? Reaction
);

public record AddContactRequest(
    string Name,
    ContactRelationship Relationship,
    string? Phone,
    string? Email,
    bool IsPrimary
);

// ── Responses ─────────────────────────────────────────────────────────────────

public record PatientSummary(
    Guid Id,
    string Mrn,
    string FullName,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    int Age,
    string Gender,
    string Status,
    string? Email,
    string? Phone,
    DateTime CreatedAt
);

public record PatientDetail(
    Guid Id,
    string Mrn,
    string FirstName,
    string LastName,
    string? MiddleName,
    string FullName,
    DateOnly DateOfBirth,
    int Age,
    string Gender,
    string BloodType,
    string MaritalStatus,
    string Status,
    string? Email,
    string? Phone,
    string? AddressLine1,
    string? AddressLine2,
    string? City,
    string? State,
    string? ZipCode,
    IEnumerable<AllergyResponse> Allergies,
    IEnumerable<ContactResponse> Contacts,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record AllergyResponse(
    Guid Id, string Substance, string Type, string Severity, string? Reaction, bool IsActive);

public record ContactResponse(
    Guid Id, string Name, string Relationship, string? Phone, string? Email, bool IsPrimary);
