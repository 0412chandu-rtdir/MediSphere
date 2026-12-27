using Microsoft.EntityFrameworkCore;
using MediSphere.Appointments.Domain.Enums;
using MediSphere.Appointments.Infrastructure.Persistence;
using MediSphere.ClinicalRecords.Domain.Enums;
using MediSphere.ClinicalRecords.Infrastructure.Persistence;
using MediSphere.Common;
using MediSphere.PatientPortal.Application.DTOs;
using MediSphere.PatientPortal.Application.Services;
using MediSphere.Patients.Infrastructure.Persistence;
using MediSphere.Prescriptions.Domain.Enums;
using MediSphere.Prescriptions.Infrastructure.Persistence;

namespace MediSphere.PatientPortal.Infrastructure.Services;

/// <summary>
/// Implements the patient portal by querying existing module DbContexts directly.
/// All queries are filtered by both TenantId and PatientId to enforce isolation.
/// Draft/unsigned clinical data is never exposed to patients.
/// </summary>
public class PatientPortalService : IPatientPortalService
{
    private readonly PatientDbContext      _patientDb;
    private readonly AppointmentDbContext  _apptDb;
    private readonly ClinicalDbContext     _clinicalDb;
    private readonly PrescriptionDbContext _rxDb;

    public PatientPortalService(
        PatientDbContext patientDb,
        AppointmentDbContext apptDb,
        ClinicalDbContext clinicalDb,
        PrescriptionDbContext rxDb)
    {
        _patientDb  = patientDb;
        _apptDb     = apptDb;
        _clinicalDb = clinicalDb;
        _rxDb       = rxDb;
    }

    // ── Resolve patient id from user id ──────────────────────────────────────
    // The Identity module links UserId <-> patient via the Patients table's
    // future UserId field. For Phase 5, we query by TenantId + patientUserId
    // treating patientUserId as the PatientId directly (the portal login flow
    // will store patientId in the JWT claim "pid" in Phase 7).
    // For now: patients log in and get their own PatientId as the "pid" claim.
    // If not found => portal returns 403.

    private async Task<Guid?> ResolvePatientIdAsync(Guid patientUserId, Guid tenantId, CancellationToken ct)
    {
        // Look for a patient whose Id matches the patientUserId claim
        // (Phase 7 will add a UserId column to Patients; for now direct match)
        var exists = await _patientDb.Patients
            .AnyAsync(p => p.Id == patientUserId && p.TenantId == tenantId, ct);
        return exists ? patientUserId : null;
    }

    // ── Profile ───────────────────────────────────────────────────────────────
    public async Task<Result<PortalPatientProfile>> GetProfileAsync(
        Guid patientUserId, Guid tenantId, CancellationToken ct = default)
    {
        var patient = await _patientDb.Patients
            .Include(p => p.Allergies)
            .Include(p => p.Contacts)
            .FirstOrDefaultAsync(p => p.Id == patientUserId && p.TenantId == tenantId, ct);

        if (patient is null)
            return Result<PortalPatientProfile>.Failure("Patient record not found.");

        return Result<PortalPatientProfile>.Success(new PortalPatientProfile(
            patient.Id, patient.Mrn, patient.FullName,
            patient.FirstName, patient.LastName,
            patient.DateOfBirth, patient.Age,
            patient.Gender.ToString(), patient.BloodType.ToString(),
            patient.Email, patient.Phone,
            patient.AddressLine1, patient.City, patient.State, patient.ZipCode,
            patient.Allergies.Where(a => a.IsActive).Select(a =>
                new PortalAllergyItem(a.Substance, a.Type.ToString(), a.Severity.ToString(), a.Reaction)),
            patient.Contacts.Select(c =>
                new PortalContactItem(c.Name, c.Relationship.ToString(), c.Phone))
        ));
    }

    // ── Dashboard ─────────────────────────────────────────────────────────────
    public async Task<Result<PortalDashboard>> GetDashboardAsync(
        Guid patientUserId, Guid tenantId, CancellationToken ct = default)
    {
        var profileResult = await GetProfileAsync(patientUserId, tenantId, ct);
        if (!profileResult.IsSuccess)
            return Result<PortalDashboard>.Failure(profileResult.Error!);

        var now = DateTime.UtcNow;

        var upcomingCount = await _apptDb.Appointments.CountAsync(a =>
            a.TenantId == tenantId && a.PatientId == patientUserId &&
            a.ScheduledStart >= now &&
            a.Status != AppointmentStatus.Cancelled, ct);

        var activeRxCount = await _rxDb.Prescriptions.CountAsync(p =>
            p.TenantId == tenantId && p.PatientId == patientUserId &&
            p.Status == PrescriptionStatus.Active, ct);

        var recentEncCount = await _clinicalDb.Encounters.CountAsync(e =>
            e.TenantId == tenantId && e.PatientId == patientUserId &&
            e.Status == EncounterStatus.Signed &&
            e.EncounterDate >= now.AddDays(-90), ct);

        // Next 3 upcoming appointments
        var nextAppts = await _apptDb.Appointments
            .Where(a => a.TenantId == tenantId && a.PatientId == patientUserId &&
                        a.ScheduledStart >= now && a.Status != AppointmentStatus.Cancelled)
            .OrderBy(a => a.ScheduledStart)
            .Take(3)
            .ToListAsync(ct);

        // Active prescriptions
        var activeRx = await _rxDb.Prescriptions
            .Include(p => p.Items)
            .Where(p => p.TenantId == tenantId && p.PatientId == patientUserId &&
                        p.Status == PrescriptionStatus.Active)
            .OrderByDescending(p => p.IssuedAt)
            .Take(5)
            .ToListAsync(ct);

        var dashboard = new PortalDashboard(
            profileResult.Value!,
            upcomingCount,
            activeRxCount,
            recentEncCount,
            nextAppts.Select(a => new PortalAppointmentItem(
                a.Id, a.ScheduledStart, a.ScheduledEnd,
                a.Type.ToString(), a.Status.ToString(),
                a.ChiefComplaint, "(provider)", null)),
            activeRx.Select(rx => new PortalPrescriptionItem(
                rx.Id, rx.Status.ToString(), rx.IssuedAt, rx.ExpiresAt,
                rx.Items.Select(i => new PortalMedicationItem(
                    i.MedicationName, i.GenericName, i.Dosage,
                    i.Route.ToString(), i.Frequency.ToString(),
                    $"{i.DurationValue} {i.DurationUnit}",
                    i.RefillsRemaining, i.Instructions))))
        );

        return Result<PortalDashboard>.Success(dashboard);
    }

    // ── Appointments ─────────────────────────────────────────────────────────
    public async Task<Result<PagedList<PortalAppointmentItem>>> GetAppointmentsAsync(
        Guid patientUserId, Guid tenantId, int page, int pageSize,
        bool upcomingOnly = false, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var q = _apptDb.Appointments
            .Where(a => a.TenantId == tenantId && a.PatientId == patientUserId);

        if (upcomingOnly)
            q = q.Where(a => a.ScheduledStart >= now && a.Status != AppointmentStatus.Cancelled);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(a => a.ScheduledStart)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        var result = items.Select(a => new PortalAppointmentItem(
            a.Id, a.ScheduledStart, a.ScheduledEnd,
            a.Type.ToString(), a.Status.ToString(),
            a.ChiefComplaint, "(provider)", null));

        return Result<PagedList<PortalAppointmentItem>>.Success(
            new PagedList<PortalAppointmentItem>(result.ToList(), total, page, pageSize));
    }

    // ── Encounters ───────────────────────────────────────────────────────────
    public async Task<Result<PagedList<PortalEncounterSummary>>> GetEncountersAsync(
        Guid patientUserId, Guid tenantId, int page, int pageSize, CancellationToken ct = default)
    {
        // Only signed encounters are visible to patients
        var q = _clinicalDb.Encounters
            .Where(e => e.TenantId == tenantId &&
                        e.PatientId == patientUserId &&
                        e.Status == EncounterStatus.Signed);

        var total = await q.CountAsync(ct);
        var items = await q
            .Include(e => e.Diagnoses)
            .Include(e => e.Notes)
            .OrderByDescending(e => e.EncounterDate)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        var result = items.Select(e => new PortalEncounterSummary(
            e.Id, e.EncounterDate, e.Type.ToString(),
            e.ChiefComplaint, "(provider)",
            e.Status == EncounterStatus.Signed,
            e.Diagnoses.Count, e.Notes.Count));

        return Result<PagedList<PortalEncounterSummary>>.Success(
            new PagedList<PortalEncounterSummary>(result.ToList(), total, page, pageSize));
    }

    public async Task<Result<PortalEncounterDetail>> GetEncounterDetailAsync(
        Guid encounterId, Guid patientUserId, Guid tenantId, CancellationToken ct = default)
    {
        var enc = await _clinicalDb.Encounters
            .Include(e => e.Vitals)
            .Include(e => e.Diagnoses)
            .Include(e => e.Notes)
            .FirstOrDefaultAsync(e =>
                e.Id == encounterId &&
                e.PatientId == patientUserId &&
                e.TenantId == tenantId &&
                e.Status == EncounterStatus.Signed, ct);  // patients see SIGNED only

        if (enc is null)
            return Result<PortalEncounterDetail>.Failure("Encounter not found or not yet available.");

        return Result<PortalEncounterDetail>.Success(new PortalEncounterDetail(
            enc.Id, enc.EncounterDate, enc.Type.ToString(), "(provider)",
            enc.ChiefComplaint, enc.Assessment, enc.Plan,
            true, enc.SignedAt,
            enc.Vitals.Select(v => new PortalVital(v.Type.ToString(), v.Value, v.Unit, v.RecordedAt)),
            enc.Diagnoses.Select(d => new PortalDiagnosis(d.Icd10Code, d.Description, d.Role.ToString(), d.DiagnosisStatus.ToString())),
            enc.Notes.Select(n => new PortalNote(n.NoteType.ToString(), n.Content, n.CreatedAt))
        ));
    }

    // ── Prescriptions ─────────────────────────────────────────────────────────
    public async Task<Result<PagedList<PortalPrescriptionItem>>> GetPrescriptionsAsync(
        Guid patientUserId, Guid tenantId, int page, int pageSize, CancellationToken ct = default)
    {
        var q = _rxDb.Prescriptions
            .Include(p => p.Items)
            .Where(p => p.TenantId == tenantId && p.PatientId == patientUserId &&
                        p.Status != PrescriptionStatus.Cancelled);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(p => p.IssuedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        var result = items.Select(rx => new PortalPrescriptionItem(
            rx.Id, rx.Status.ToString(), rx.IssuedAt, rx.ExpiresAt,
            rx.Items.Select(i => new PortalMedicationItem(
                i.MedicationName, i.GenericName, i.Dosage,
                i.Route.ToString(), i.Frequency.ToString(),
                $"{i.DurationValue} {i.DurationUnit}",
                i.RefillsRemaining, i.Instructions))));

        return Result<PagedList<PortalPrescriptionItem>>.Success(
            new PagedList<PortalPrescriptionItem>(result.ToList(), total, page, pageSize));
    }
}
