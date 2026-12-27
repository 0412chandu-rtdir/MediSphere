using MediSphere.Domain;
using MediSphere.Patients.Domain.Enums;

namespace MediSphere.Patients.Domain.Entities;

/// <summary>
/// Core patient aggregate. Holds demographic and clinical-identity data.
/// TenantId = OrganizationId — a patient record belongs to one org.
/// </summary>
public class Patient : Entity, ITenantEntity
{
    public Guid TenantId { get; private set; }

    // ── Demographics ─────────────────────────────────────────────────────────
    public string FirstName   { get; private set; } = default!;
    public string LastName    { get; private set; } = default!;
    public string? MiddleName { get; private set; }
    public DateOnly DateOfBirth { get; private set; }
    public Gender Gender      { get; private set; }
    public BloodType BloodType { get; private set; }
    public MaritalStatus MaritalStatus { get; private set; }
    public PatientStatus Status { get; private set; } = PatientStatus.Active;

    // ── Contact ───────────────────────────────────────────────────────────────
    public string? Email       { get; private set; }
    public string? Phone       { get; private set; }
    public string? AddressLine1 { get; private set; }
    public string? AddressLine2 { get; private set; }
    public string? City        { get; private set; }
    public string? State       { get; private set; }
    public string? ZipCode     { get; private set; }

    // ── MRN (tenant-unique medical record number) ────────────────────────────
    public string Mrn { get; private set; } = default!;

    // ── Navigation ────────────────────────────────────────────────────────────
    private readonly List<PatientContact> _contacts = new();
    public IReadOnlyList<PatientContact> Contacts => _contacts.AsReadOnly();

    private readonly List<PatientAllergy> _allergies = new();
    public IReadOnlyList<PatientAllergy> Allergies => _allergies.AsReadOnly();

    private readonly List<PatientIdentifier> _identifiers = new();
    public IReadOnlyList<PatientIdentifier> Identifiers => _identifiers.AsReadOnly();

    // ── Factory ───────────────────────────────────────────────────────────────
    private Patient() { }

    public static Patient Create(
        Guid tenantId,
        string firstName,
        string lastName,
        DateOnly dateOfBirth,
        Gender gender,
        string mrn,
        string? email = null,
        string? phone = null,
        string? middleName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        ArgumentException.ThrowIfNullOrWhiteSpace(mrn);

        return new Patient
        {
            TenantId    = tenantId,
            FirstName   = firstName.Trim(),
            LastName    = lastName.Trim(),
            MiddleName  = middleName?.Trim(),
            DateOfBirth = dateOfBirth,
            Gender      = gender,
            Mrn         = mrn,
            Email       = email?.Trim().ToLowerInvariant(),
            Phone       = phone?.Trim(),
        };
    }

    // ── Mutations ─────────────────────────────────────────────────────────────
    public void UpdateDemographics(
        string firstName, string lastName, DateOnly dob, Gender gender,
        MaritalStatus maritalStatus, BloodType bloodType, string? middleName = null)
    {
        FirstName     = firstName.Trim();
        LastName      = lastName.Trim();
        MiddleName    = middleName?.Trim();
        DateOfBirth   = dob;
        Gender        = gender;
        MaritalStatus = maritalStatus;
        BloodType     = bloodType;
        Touch();
    }

    public void UpdateContact(string? email, string? phone,
        string? line1, string? line2, string? city, string? state, string? zip)
    {
        Email        = email?.Trim().ToLowerInvariant();
        Phone        = phone?.Trim();
        AddressLine1 = line1?.Trim();
        AddressLine2 = line2?.Trim();
        City         = city?.Trim();
        State        = state?.Trim();
        ZipCode      = zip?.Trim();
        Touch();
    }

    public void Deactivate() { Status = PatientStatus.Inactive; Touch(); }
    public void MarkDeceased() { Status = PatientStatus.Deceased; Touch(); }

    public PatientAllergy AddAllergy(string substance, AllergyType type,
        AllergySeverity severity, string? reaction = null)
    {
        var allergy = PatientAllergy.Create(Id, TenantId, substance, type, severity, reaction);
        _allergies.Add(allergy);
        Touch();
        return allergy;
    }

    public PatientContact AddContact(string name, ContactRelationship relationship,
        string? phone = null, string? email = null, bool isPrimary = false)
    {
        var contact = PatientContact.Create(Id, TenantId, name, relationship, phone, email, isPrimary);
        _contacts.Add(contact);
        Touch();
        return contact;
    }

    public string FullName => MiddleName is null
        ? $"{FirstName} {LastName}"
        : $"{FirstName} {MiddleName} {LastName}";

    public int Age => CalculateAge(DateOfBirth);

    private static int CalculateAge(DateOnly dob)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = today.Year - dob.Year;
        if (dob.AddYears(age) > today) age--;
        return age;
    }
}
