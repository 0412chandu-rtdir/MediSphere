using Microsoft.EntityFrameworkCore;
using MediSphere.Common;
using MediSphere.Fhir.Application.DTOs;
using MediSphere.Fhir.Application.Services;
using MediSphere.Patients.Domain.Enums;
using MediSphere.Patients.Infrastructure.Persistence;
using MediSphere.Providers.Infrastructure.Persistence;
using MediSphere.Appointments.Infrastructure.Persistence;
using MediSphere.ClinicalRecords.Domain.Enums;
using MediSphere.ClinicalRecords.Infrastructure.Persistence;

namespace MediSphere.Fhir.Infrastructure.Services;

/// <summary>
/// Read-only FHIR R4 mapper over existing module DbContexts.
/// Every read is tenant-scoped: TenantId is always part of the query.
/// Nothing is persisted here — FHIR is a projection of internal data.
/// </summary>
public class FhirService : IFhirService
{
    private const string MrnSystem     = "urn:medisphere:id:mrn";
    private const string InternalSystem = "urn:medisphere:id:internal";
    private const string NpiSystem     = "http://hl7.org/fhir/sid/us-npi";
    private const string V3ActCode     = "http://terminology.hl7.org/CodeSystem/v3-ActCode";
    private const string V3Marital     = "http://terminology.hl7.org/CodeSystem/v3-MaritalStatus";
    private const string AppointmentTypeSystem = "http://terminology.hl7.org/CodeSystem/v2-0277";

    private readonly PatientDbContext     _patients;
    private readonly ProviderDbContext     _providers;
    private readonly AppointmentDbContext  _appointments;
    private readonly ClinicalDbContext     _clinical;

    public FhirService(
        PatientDbContext patients,
        ProviderDbContext providers,
        AppointmentDbContext appointments,
        ClinicalDbContext clinical)
    {
        _patients     = patients;
        _providers    = providers;
        _appointments = appointments;
        _clinical     = clinical;
    }

    // ── Patient ───────────────────────────────────────────────────────────────
    public async Task<Result<FhirPatient>> GetPatientAsync(Guid patientId, Guid tenantId, CancellationToken ct = default)
    {
        var patient = await _patients.Patients
            .Include(p => p.Identifiers)
            .FirstOrDefaultAsync(p => p.Id == patientId && p.TenantId == tenantId, ct);

        if (patient is null)
            return Result<FhirPatient>.Failure("Patient not found for this organization.");

        var identifiers = new List<FhirIdentifier>
        {
            new(MrnSystem, patient.Mrn, "usual"),
            new(InternalSystem, patient.Id.ToString(), "official"),
        };
        identifiers.AddRange(patient.Identifiers
            .Select(i => new FhirIdentifier($"urn:medisphere:id:{i.System.ToLowerInvariant()}", i.Value)));

        var telecom = new List<FhirContactPoint>();
        if (!string.IsNullOrWhiteSpace(patient.Phone))
            telecom.Add(new FhirContactPoint("phone", patient.Phone, "mobile"));
        if (!string.IsNullOrWhiteSpace(patient.Email))
            telecom.Add(new FhirContactPoint("email", patient.Email, "home"));

        var given = new List<string> { patient.FirstName };
        if (!string.IsNullOrWhiteSpace(patient.MiddleName))
            given.Add(patient.MiddleName);

        var address = patient.AddressLine1 is null && patient.City is null
            ? null
            : new List<FhirAddress>
            {
                new(patient.AddressLine1, patient.City, patient.State, patient.ZipCode)
            };

        return Result<FhirPatient>.Success(new FhirPatient(
            ResourceType: "Patient",
            Id: patient.Id.ToString(),
            Meta: new FhirMeta(patient.Id.ToString(), patient.UpdatedAt.ToString("O")),
            Identifier: identifiers,
            Active: patient.Status == PatientStatus.Active,
            Name: new[] { new FhirHumanName("official", patient.LastName, given) },
            Telecom: telecom,
            Gender: MapGender(patient.Gender),
            BirthDate: patient.DateOfBirth.ToString("yyyy-MM-dd"),
            Address: address,
            MaritalStatus: MapMaritalStatus(patient.MaritalStatus)));
    }

    // ── Practitioner ──────────────────────────────────────────────────────────
    public async Task<Result<FhirPractitioner>> GetPractitionerAsync(Guid providerId, Guid tenantId, CancellationToken ct = default)
    {
        var provider = await _providers.Providers
            .FirstOrDefaultAsync(p => p.Id == providerId && p.TenantId == tenantId, ct);

        if (provider is null)
            return Result<FhirPractitioner>.Failure("Practitioner not found for this organization.");

        var identifiers = new List<FhirIdentifier> { new(InternalSystem, provider.Id.ToString(), "official") };
        if (!string.IsNullOrWhiteSpace(provider.Npi))
            identifiers.Add(new FhirIdentifier(NpiSystem, provider.Npi, "official"));

        var given = new List<string> { provider.FirstName };
        if (!string.IsNullOrWhiteSpace(provider.MiddleName))
            given.Add(provider.MiddleName);

        var qualification = provider.Specialization is null
            ? null
            : new List<FhirCodeableConcept>
            {
                new(new[] { new FhirCoding("http://nucc.org/provider-taxonomy", provider.Specialization, provider.Specialization) },
                    provider.Specialization)
            };

        return Result<FhirPractitioner>.Success(new FhirPractitioner(
            ResourceType: "Practitioner",
            Id: provider.Id.ToString(),
            Meta: new FhirMeta(provider.Id.ToString(), provider.UpdatedAt.ToString("O")),
            Identifier: identifiers,
            Active: provider.Status == Providers.Domain.Enums.ProviderStatus.Active,
            Name: new[] { new FhirHumanName("official", provider.LastName, given) },
            Telecom: null,
            Qualification: qualification));
    }

    // ── Appointment ────────────────────────────────────────────────────────────
    public async Task<Result<FhirAppointment>> GetAppointmentAsync(Guid appointmentId, Guid tenantId, CancellationToken ct = default)
    {
        var appt = await _appointments.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.TenantId == tenantId, ct);

        if (appt is null)
            return Result<FhirAppointment>.Failure("Appointment not found for this organization.");

        return Result<FhirAppointment>.Success(new FhirAppointment(
            ResourceType: "Appointment",
            Id: appt.Id.ToString(),
            Meta: new FhirMeta(appt.Id.ToString(), appt.UpdatedAt.ToString("O")),
            Status: MapAppointmentStatus(appt.Status),
            AppointmentType: new FhirCodeableConcept(
                new[] { new FhirCoding(AppointmentTypeSystem, MapAppointmentTypeCode(appt.Type), appt.Type.ToString()) },
                appt.Type.ToString()),
            Description: appt.ChiefComplaint,
            Start: appt.ScheduledStart.ToString("O"),
            End: appt.ScheduledEnd.ToString("O"),
            MinutesDuration: (int)Math.Max(1, (appt.ScheduledEnd - appt.ScheduledStart).TotalMinutes),
            Participant: new[]
            {
                new FhirAppointmentParticipant(
                    new FhirReference($"Patient/{appt.PatientId}", "Patient"), "required", "accepted"),
                new FhirAppointmentParticipant(
                    new FhirReference($"Practitioner/{appt.ProviderId}", "Provider"), "required", "accepted"),
            }));
    }

    // ── Encounter ──────────────────────────────────────────────────────────────
    public async Task<Result<FhirEncounter>> GetEncounterAsync(Guid encounterId, Guid tenantId, CancellationToken ct = default)
    {
        var encounter = await _clinical.Encounters
            .FirstOrDefaultAsync(e => e.Id == encounterId && e.TenantId == tenantId, ct);

        if (encounter is null)
            return Result<FhirEncounter>.Failure("Encounter not found for this organization.");

        var reason = encounter.ChiefComplaint is null
            ? null
            : new List<FhirCodeableConcept>
            {
                new(Array.Empty<FhirCoding>(), encounter.ChiefComplaint)
            };

        return Result<FhirEncounter>.Success(new FhirEncounter(
            ResourceType: "Encounter",
            Id: encounter.Id.ToString(),
            Meta: new FhirMeta(encounter.Id.ToString(), encounter.UpdatedAt.ToString("O")),
            Status: MapEncounterStatus(encounter.Status),
            Class: new FhirCoding(V3ActCode, MapEncounterClassCode(encounter.Type), encounter.Type.ToString()),
            Type: null,
            Subject: new FhirReference($"Patient/{encounter.PatientId}", "Patient"),
            Participant: new[]
            {
                new FhirEncounterParticipant(
                    null,
                    new FhirReference($"Practitioner/{encounter.ProviderId}", "Provider"))
            },
            Period: new FhirPeriod(
                encounter.EncounterDate.ToString("O"),
                encounter.SignedAt?.ToString("O")),
            ReasonCode: reason));
    }

    // ── Code mappings ─────────────────────────────────────────────────────────
    private static string MapGender(Gender gender) => gender switch
    {
        Gender.Male   => "male",
        Gender.Female => "female",
        Gender.Other  => "other",
        _             => "unknown",
    };

    private static FhirCodeableConcept? MapMaritalStatus(MaritalStatus status) => status switch
    {
        MaritalStatus.Unknown => null,
        MaritalStatus.Single  => Marital("S", "Never Married"),
        MaritalStatus.Married => Marital("M", "Married"),
        MaritalStatus.Divorced=> Marital("D", "Divorced"),
        MaritalStatus.Widowed => Marital("W", "Widowed"),
        MaritalStatus.Separated => Marital("L", "Legally Separated"),
        _ => null,
    };

    private static FhirCodeableConcept Marital(string code, string display)
        => new(new[] { new FhirCoding(V3Marital, code, display) }, display);

    private static string MapAppointmentStatus(Appointments.Domain.Enums.AppointmentStatus status) => status switch
    {
        Appointments.Domain.Enums.AppointmentStatus.Cancelled  => "cancelled",
        Appointments.Domain.Enums.AppointmentStatus.NoShow     => "noshow",
        Appointments.Domain.Enums.AppointmentStatus.CheckedIn  => "arrived",
        Appointments.Domain.Enums.AppointmentStatus.InProgress => "arrived",
        Appointments.Domain.Enums.AppointmentStatus.Completed  => "fulfilled",
        _ => "booked",
    };

    private static string MapAppointmentTypeCode(Appointments.Domain.Enums.AppointmentType type) => type switch
    {
        Appointments.Domain.Enums.AppointmentType.NewPatient    => "NEW",
        Appointments.Domain.Enums.AppointmentType.FollowUp      => "FOLLOWUP",
        Appointments.Domain.Enums.AppointmentType.RoutineCheckup => "CHECKUP",
        Appointments.Domain.Enums.AppointmentType.Urgent        => "URGENT",
        Appointments.Domain.Enums.AppointmentType.Telehealth    => "TELEHEALTH",
        _ => "GEN",
    };

    private static string MapEncounterStatus(EncounterStatus status) => status switch
    {
        EncounterStatus.Draft      => "planned",
        EncounterStatus.InProgress => "in-progress",
        EncounterStatus.Cancelled  => "cancelled",
        _ => "finished",
    };

    private static string MapEncounterClassCode(EncounterType type) => type switch
    {
        EncounterType.InpatientAdmission => "IMP",
        EncounterType.EmergencyVisit     => "EMR",
        EncounterType.Telehealth         => "VR",
        EncounterType.NursingVisit       => "SS",
        _ => "AMB",
    };
}
