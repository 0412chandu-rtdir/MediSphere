using Microsoft.EntityFrameworkCore;
using MediSphere.Common;
using MediSphere.Patients.Application.DTOs;
using MediSphere.Patients.Application.Services;
using MediSphere.Patients.Domain.Entities;
using MediSphere.Patients.Domain.Enums;
using MediSphere.Patients.Infrastructure.Persistence;

namespace MediSphere.Patients.Infrastructure.Services;

public class PatientService : IPatientService
{
    private readonly PatientDbContext _db;

    public PatientService(PatientDbContext db) => _db = db;

    public async Task<Result<PatientSummary>> RegisterAsync(
        RegisterPatientRequest req, Guid tenantId, CancellationToken ct = default)
    {
        // Generate MRN: PAT-{year}-{6-digit sequence}
        var count = await _db.Patients.CountAsync(p => p.TenantId == tenantId, ct);
        var mrn = $"PAT-{DateTime.UtcNow.Year}-{(count + 1):D6}";

        var patient = Patient.Create(
            tenantId,
            req.FirstName, req.LastName,
            req.DateOfBirth, req.Gender,
            mrn, req.Email, req.Phone, req.MiddleName);

        if (req.BloodType.HasValue || req.MaritalStatus.HasValue)
        {
            patient.UpdateDemographics(
                req.FirstName, req.LastName, req.DateOfBirth, req.Gender,
                req.MaritalStatus ?? MaritalStatus.Unknown,
                req.BloodType ?? BloodType.Unknown,
                req.MiddleName);
        }

        if (req.AddressLine1 is not null || req.City is not null)
        {
            patient.UpdateContact(req.Email, req.Phone,
                req.AddressLine1, req.AddressLine2, req.City, req.State, req.ZipCode);
        }

        _db.Patients.Add(patient);
        await _db.SaveChangesAsync(ct);

        return Result<PatientSummary>.Success(ToSummary(patient));
    }

    public async Task<Result<PatientDetail>> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var patient = await _db.Patients
            .Include(p => p.Allergies)
            .Include(p => p.Contacts)
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct);

        return patient is null
            ? Result<PatientDetail>.Failure("Patient not found.")
            : Result<PatientDetail>.Success(ToDetail(patient));
    }

    public async Task<Result<PatientDetail>> UpdateAsync(
        Guid id, UpdatePatientRequest req, Guid tenantId, CancellationToken ct = default)
    {
        var patient = await _db.Patients
            .Include(p => p.Allergies)
            .Include(p => p.Contacts)
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct);

        if (patient is null) return Result<PatientDetail>.Failure("Patient not found.");

        patient.UpdateDemographics(req.FirstName, req.LastName, req.DateOfBirth,
            req.Gender, req.MaritalStatus, req.BloodType, req.MiddleName);
        patient.UpdateContact(req.Email, req.Phone,
            req.AddressLine1, req.AddressLine2, req.City, req.State, req.ZipCode);

        await _db.SaveChangesAsync(ct);
        return Result<PatientDetail>.Success(ToDetail(patient));
    }

    public async Task<Result<PagedList<PatientSummary>>> SearchAsync(
        string? query, int page, int pageSize, Guid tenantId, CancellationToken ct = default)
    {
        var q = _db.Patients.Where(p => p.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query))
        {
            var lower = query.ToLower();
            q = q.Where(p =>
                p.FirstName.ToLower().Contains(lower) ||
                p.LastName.ToLower().Contains(lower) ||
                p.Mrn.ToLower().Contains(lower) ||
                (p.Email != null && p.Email.ToLower().Contains(lower)));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return Result<PagedList<PatientSummary>>.Success(
            new PagedList<PatientSummary>(items.Select(ToSummary).ToList(), total, page, pageSize));
    }

    public async Task<Result<AllergyResponse>> AddAllergyAsync(
        Guid patientId, AddAllergyRequest req, Guid tenantId, CancellationToken ct = default)
    {
        var patient = await _db.Patients
            .Include(p => p.Allergies)
            .FirstOrDefaultAsync(p => p.Id == patientId && p.TenantId == tenantId, ct);

        if (patient is null) return Result<AllergyResponse>.Failure("Patient not found.");

        var allergy = patient.AddAllergy(req.Substance, req.Type, req.Severity, req.Reaction);
        await _db.SaveChangesAsync(ct);

        return Result<AllergyResponse>.Success(
            new AllergyResponse(allergy.Id, allergy.Substance,
                allergy.Type.ToString(), allergy.Severity.ToString(), allergy.Reaction, allergy.IsActive));
    }

    public async Task<Result<ContactResponse>> AddContactAsync(
        Guid patientId, AddContactRequest req, Guid tenantId, CancellationToken ct = default)
    {
        var patient = await _db.Patients
            .Include(p => p.Contacts)
            .FirstOrDefaultAsync(p => p.Id == patientId && p.TenantId == tenantId, ct);

        if (patient is null) return Result<ContactResponse>.Failure("Patient not found.");

        var contact = patient.AddContact(req.Name, req.Relationship, req.Phone, req.Email, req.IsPrimary);
        await _db.SaveChangesAsync(ct);

        return Result<ContactResponse>.Success(
            new ContactResponse(contact.Id, contact.Name,
                contact.Relationship.ToString(), contact.Phone, contact.Email, contact.IsPrimary));
    }

    public async Task<Result> DeactivateAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var patient = await _db.Patients.FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct);
        if (patient is null) return Result.Failure("Patient not found.");
        patient.Deactivate();
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    // ── Mappers ───────────────────────────────────────────────────────────────
    private static PatientSummary ToSummary(Patient p) => new(
        p.Id, p.Mrn, p.FullName, p.FirstName, p.LastName,
        p.DateOfBirth, p.Age, p.Gender.ToString(), p.Status.ToString(),
        p.Email, p.Phone, p.CreatedAt);

    private static PatientDetail ToDetail(Patient p) => new(
        p.Id, p.Mrn, p.FirstName, p.LastName, p.MiddleName, p.FullName,
        p.DateOfBirth, p.Age, p.Gender.ToString(), p.BloodType.ToString(),
        p.MaritalStatus.ToString(), p.Status.ToString(),
        p.Email, p.Phone,
        p.AddressLine1, p.AddressLine2, p.City, p.State, p.ZipCode,
        p.Allergies.Select(a => new AllergyResponse(a.Id, a.Substance,
            a.Type.ToString(), a.Severity.ToString(), a.Reaction, a.IsActive)),
        p.Contacts.Select(c => new ContactResponse(c.Id, c.Name,
            c.Relationship.ToString(), c.Phone, c.Email, c.IsPrimary)),
        p.CreatedAt, p.UpdatedAt);
}
