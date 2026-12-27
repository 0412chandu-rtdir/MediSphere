using MediSphere.ClinicalRecords.Application.DTOs;
using MediSphere.Common;

namespace MediSphere.ClinicalRecords.Application.Services;

public interface IEncounterService
{
    Task<Result<EncounterSummary>> CreateAsync(CreateEncounterRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<EncounterDetail>> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<Result<PagedList<EncounterSummary>>> ListForPatientAsync(Guid patientId, Guid tenantId, int page, int pageSize, CancellationToken ct = default);

    Task<Result<EncounterDetail>> UpdateNarrativeAsync(Guid id, UpdateNarrativeRequest request, Guid tenantId, CancellationToken ct = default);
    Task<Result<VitalResponse>> RecordVitalAsync(Guid encounterId, RecordVitalRequest request, Guid tenantId, Guid recordedBy, CancellationToken ct = default);
    Task<Result<DiagnosisResponse>> AddDiagnosisAsync(Guid encounterId, AddDiagnosisRequest request, Guid tenantId, Guid addedBy, CancellationToken ct = default);
    Task<Result<NoteResponse>> AddNoteAsync(Guid encounterId, AddNoteRequest request, Guid tenantId, Guid authorId, CancellationToken ct = default);
    Task<Result<TreatmentPlanResponse>> AddTreatmentPlanAsync(Guid encounterId, AddTreatmentPlanRequest request, Guid tenantId, Guid authorId, CancellationToken ct = default);

    Task<Result<EncounterDetail>> SignAsync(Guid id, Guid tenantId, Guid signedBy, CancellationToken ct = default);
    Task<Result<EncounterSummary>> AmendAsync(Guid id, AmendEncounterRequest request, Guid tenantId, Guid amendedBy, CancellationToken ct = default);
    Task<Result> CancelAsync(Guid id, Guid tenantId, CancellationToken ct = default);
}
