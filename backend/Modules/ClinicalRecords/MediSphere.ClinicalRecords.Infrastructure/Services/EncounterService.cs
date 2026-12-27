using Microsoft.EntityFrameworkCore;
using MediSphere.ClinicalRecords.Application.DTOs;
using MediSphere.ClinicalRecords.Application.Services;
using MediSphere.ClinicalRecords.Domain.Entities;
using MediSphere.ClinicalRecords.Infrastructure.Persistence;
using MediSphere.Common;

namespace MediSphere.ClinicalRecords.Infrastructure.Services;

public class EncounterService : IEncounterService
{
    private readonly ClinicalDbContext _db;

    public EncounterService(ClinicalDbContext db) => _db = db;

    public async Task<Result<EncounterSummary>> CreateAsync(
        CreateEncounterRequest req, Guid tenantId, CancellationToken ct = default)
    {
        var encounter = Encounter.Create(
            tenantId, req.PatientId, req.ProviderId,
            req.Type, req.EncounterDate, req.AppointmentId);

        _db.Encounters.Add(encounter);
        await _db.SaveChangesAsync(ct);

        return Result<EncounterSummary>.Success(ToSummary(encounter));
    }

    public async Task<Result<EncounterDetail>> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var enc = await LoadFull(id, tenantId, ct);
        return enc is null
            ? Result<EncounterDetail>.Failure("Encounter not found.")
            : Result<EncounterDetail>.Success(ToDetail(enc));
    }

    public async Task<Result<PagedList<EncounterSummary>>> ListForPatientAsync(
        Guid patientId, Guid tenantId, int page, int pageSize, CancellationToken ct = default)
    {
        var q = _db.Encounters.Where(e => e.TenantId == tenantId && e.PatientId == patientId);
        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(e => e.EncounterDate)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        return Result<PagedList<EncounterSummary>>.Success(
            new PagedList<EncounterSummary>(items.Select(ToSummary).ToList(), total, page, pageSize));
    }

    public async Task<Result<EncounterDetail>> UpdateNarrativeAsync(
        Guid id, UpdateNarrativeRequest req, Guid tenantId, CancellationToken ct = default)
    {
        var enc = await LoadFull(id, tenantId, ct);
        if (enc is null) return Result<EncounterDetail>.Failure("Encounter not found.");

        try { enc.UpdateNarrative(req.ChiefComplaint, req.Hpi, req.ReviewOfSystems, req.PhysicalExamination, req.Assessment, req.Plan); }
        catch (InvalidOperationException ex) { return Result<EncounterDetail>.Failure(ex.Message); }

        await _db.SaveChangesAsync(ct);
        return Result<EncounterDetail>.Success(ToDetail(enc));
    }

    public async Task<Result<VitalResponse>> RecordVitalAsync(
        Guid encounterId, RecordVitalRequest req, Guid tenantId, Guid recordedBy, CancellationToken ct = default)
    {
        var enc = await LoadFull(encounterId, tenantId, ct);
        if (enc is null) return Result<VitalResponse>.Failure("Encounter not found.");

        try
        {
            var vital = enc.RecordVital(req.Type, req.Value, req.Unit, recordedBy);
            await _db.SaveChangesAsync(ct);
            return Result<VitalResponse>.Success(
                new VitalResponse(vital.Id, vital.Type.ToString(), vital.Value, vital.Unit, vital.RecordedById, vital.RecordedAt));
        }
        catch (InvalidOperationException ex) { return Result<VitalResponse>.Failure(ex.Message); }
    }

    public async Task<Result<DiagnosisResponse>> AddDiagnosisAsync(
        Guid encounterId, AddDiagnosisRequest req, Guid tenantId, Guid addedBy, CancellationToken ct = default)
    {
        var enc = await LoadFull(encounterId, tenantId, ct);
        if (enc is null) return Result<DiagnosisResponse>.Failure("Encounter not found.");

        try
        {
            var dx = enc.AddDiagnosis(req.Icd10Code, req.Description, req.Role, req.Status, addedBy);
            if (req.Notes is not null) dx.AddNote(req.Notes);
            await _db.SaveChangesAsync(ct);
            return Result<DiagnosisResponse>.Success(
                new DiagnosisResponse(dx.Id, dx.Icd10Code, dx.Description,
                    dx.Role.ToString(), dx.DiagnosisStatus.ToString(), dx.Notes));
        }
        catch (Exception ex) { return Result<DiagnosisResponse>.Failure(ex.Message); }
    }

    public async Task<Result<NoteResponse>> AddNoteAsync(
        Guid encounterId, AddNoteRequest req, Guid tenantId, Guid authorId, CancellationToken ct = default)
    {
        var enc = await LoadFull(encounterId, tenantId, ct);
        if (enc is null) return Result<NoteResponse>.Failure("Encounter not found.");

        try
        {
            var note = enc.AddNote(req.NoteType, req.Content, authorId);
            await _db.SaveChangesAsync(ct);
            return Result<NoteResponse>.Success(
                new NoteResponse(note.Id, note.NoteType.ToString(), note.Content, note.AuthorId, note.CreatedAt));
        }
        catch (InvalidOperationException ex) { return Result<NoteResponse>.Failure(ex.Message); }
    }

    public async Task<Result<TreatmentPlanResponse>> AddTreatmentPlanAsync(
        Guid encounterId, AddTreatmentPlanRequest req, Guid tenantId, Guid authorId, CancellationToken ct = default)
    {
        var enc = await LoadFull(encounterId, tenantId, ct);
        if (enc is null) return Result<TreatmentPlanResponse>.Failure("Encounter not found.");

        try
        {
            var plan = enc.AddTreatmentPlan(req.Description, authorId);
            await _db.SaveChangesAsync(ct);
            return Result<TreatmentPlanResponse>.Success(
                new TreatmentPlanResponse(plan.Id, plan.Description, plan.AuthorId, plan.IsCompleted, plan.CreatedAt));
        }
        catch (InvalidOperationException ex) { return Result<TreatmentPlanResponse>.Failure(ex.Message); }
    }

    public async Task<Result<EncounterDetail>> SignAsync(
        Guid id, Guid tenantId, Guid signedBy, CancellationToken ct = default)
    {
        var enc = await LoadFull(id, tenantId, ct);
        if (enc is null) return Result<EncounterDetail>.Failure("Encounter not found.");

        try { enc.Sign(signedBy); }
        catch (InvalidOperationException ex) { return Result<EncounterDetail>.Failure(ex.Message); }

        await _db.SaveChangesAsync(ct);
        return Result<EncounterDetail>.Success(ToDetail(enc));
    }

    public async Task<Result<EncounterSummary>> AmendAsync(
        Guid id, AmendEncounterRequest req, Guid tenantId, Guid amendedBy, CancellationToken ct = default)
    {
        var enc = await LoadFull(id, tenantId, ct);
        if (enc is null) return Result<EncounterSummary>.Failure("Encounter not found.");

        try
        {
            var amendment = enc.CreateAmendment(req.Reason, amendedBy);
            _db.Encounters.Add(amendment);
            await _db.SaveChangesAsync(ct);
            return Result<EncounterSummary>.Success(ToSummary(amendment));
        }
        catch (InvalidOperationException ex) { return Result<EncounterSummary>.Failure(ex.Message); }
    }

    public async Task<Result> CancelAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var enc = await _db.Encounters.FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId, ct);
        if (enc is null) return Result.Failure("Encounter not found.");
        try { enc.Cancel(); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private Task<Encounter?> LoadFull(Guid id, Guid tenantId, CancellationToken ct)
        => _db.Encounters
            .Include(e => e.Vitals)
            .Include(e => e.Diagnoses)
            .Include(e => e.Notes)
            .Include(e => e.TreatmentPlans)
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId, ct);

    private static EncounterSummary ToSummary(Encounter e) => new(
        e.Id, e.PatientId, e.ProviderId,
        e.Type.ToString(), e.Status.ToString(),
        e.EncounterDate, e.ChiefComplaint,
        e.Status == Domain.Enums.EncounterStatus.Signed, e.SignedAt,
        e.CreatedAt);

    private static EncounterDetail ToDetail(Encounter e) => new(
        e.Id, e.TenantId, e.PatientId, e.ProviderId, e.AppointmentId,
        e.Type.ToString(), e.Status.ToString(), e.EncounterDate,
        e.ChiefComplaint, e.HistoryOfPresentIllness, e.ReviewOfSystems,
        e.PhysicalExamination, e.Assessment, e.Plan,
        e.Status == Domain.Enums.EncounterStatus.Signed, e.SignedById, e.SignedAt,
        e.AmendedFromId,
        e.Vitals.Select(v => new VitalResponse(v.Id, v.Type.ToString(), v.Value, v.Unit, v.RecordedById, v.RecordedAt)),
        e.Diagnoses.Select(d => new DiagnosisResponse(d.Id, d.Icd10Code, d.Description, d.Role.ToString(), d.DiagnosisStatus.ToString(), d.Notes)),
        e.Notes.Select(n => new NoteResponse(n.Id, n.NoteType.ToString(), n.Content, n.AuthorId, n.CreatedAt)),
        e.TreatmentPlans.Select(t => new TreatmentPlanResponse(t.Id, t.Description, t.AuthorId, t.IsCompleted, t.CreatedAt)),
        e.CreatedAt, e.UpdatedAt);
}
