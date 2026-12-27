using MediSphere.ClinicalRecords.Domain.Enums;
using MediSphere.Domain;

namespace MediSphere.ClinicalRecords.Domain.Entities;

/// <summary>
/// An Encounter is the core EHR aggregate.
/// Once Signed, the encounter content is immutable.
/// Corrections are made via Amendment (creates a new Encounter linked to this one).
/// </summary>
public class Encounter : Entity, ITenantEntity
{
    public Guid TenantId      { get; private set; }
    public Guid PatientId     { get; private set; }
    public Guid ProviderId    { get; private set; }
    public Guid? AppointmentId { get; private set; }

    public EncounterType Type      { get; private set; }
    public EncounterStatus Status  { get; private set; } = EncounterStatus.Draft;

    public DateTime EncounterDate  { get; private set; }
    public string? ChiefComplaint  { get; private set; }
    public string? HistoryOfPresentIllness { get; private set; }
    public string? ReviewOfSystems { get; private set; }
    public string? PhysicalExamination    { get; private set; }
    public string? Assessment             { get; private set; }
    public string? Plan                   { get; private set; }

    // Signing
    public Guid?     SignedById  { get; private set; }
    public DateTime? SignedAt    { get; private set; }

    // Amendment chain
    public Guid? AmendedFromId   { get; private set; }  // set on the new amendment
    public Guid? AmendmentReason { get; private set; }  // not used as FK, just stores the reason id

    // ── Children ─────────────────────────────────────────────────────────────
    private readonly List<VitalObservation> _vitals = new();
    public IReadOnlyList<VitalObservation> Vitals => _vitals.AsReadOnly();

    private readonly List<Diagnosis> _diagnoses = new();
    public IReadOnlyList<Diagnosis> Diagnoses => _diagnoses.AsReadOnly();

    private readonly List<ClinicalNote> _notes = new();
    public IReadOnlyList<ClinicalNote> Notes => _notes.AsReadOnly();

    private readonly List<TreatmentPlan> _treatmentPlans = new();
    public IReadOnlyList<TreatmentPlan> TreatmentPlans => _treatmentPlans.AsReadOnly();

    private Encounter() { }

    public static Encounter Create(
        Guid tenantId, Guid patientId, Guid providerId,
        EncounterType type, DateTime encounterDate,
        Guid? appointmentId = null)
    {
        return new Encounter
        {
            TenantId      = tenantId,
            PatientId     = patientId,
            ProviderId    = providerId,
            Type          = type,
            EncounterDate = encounterDate,
            AppointmentId = appointmentId,
        };
    }

    // ── Mutations ─────────────────────────────────────────────────────────────
    public void UpdateNarrative(
        string? chiefComplaint,
        string? hpi,
        string? reviewOfSystems,
        string? physicalExam,
        string? assessment,
        string? plan)
    {
        EnsureNotSigned();
        ChiefComplaint             = chiefComplaint?.Trim();
        HistoryOfPresentIllness    = hpi?.Trim();
        ReviewOfSystems            = reviewOfSystems?.Trim();
        PhysicalExamination        = physicalExam?.Trim();
        Assessment                 = assessment?.Trim();
        Plan                       = plan?.Trim();
        Status = EncounterStatus.InProgress;
        Touch();
    }

    public VitalObservation RecordVital(VitalType type, decimal value, string unit, Guid recordedBy)
    {
        EnsureNotSigned();
        var vital = VitalObservation.Create(Id, TenantId, type, value, unit, recordedBy);
        _vitals.Add(vital);
        Touch();
        return vital;
    }

    public Diagnosis AddDiagnosis(string icd10Code, string description,
        DiagnosisRole role, DiagnosisStatus diagStatus, Guid addedBy)
    {
        EnsureNotSigned();
        var dx = Diagnosis.Create(Id, TenantId, icd10Code, description, role, diagStatus, addedBy);
        _diagnoses.Add(dx);
        Touch();
        return dx;
    }

    public ClinicalNote AddNote(NoteType noteType, string content, Guid authorId)
    {
        EnsureNotSigned();
        var note = ClinicalNote.Create(Id, TenantId, noteType, content, authorId);
        _notes.Add(note);
        Touch();
        return note;
    }

    public TreatmentPlan AddTreatmentPlan(string description, Guid authorId)
    {
        EnsureNotSigned();
        var plan = TreatmentPlan.Create(Id, TenantId, description, authorId);
        _treatmentPlans.Add(plan);
        Touch();
        return plan;
    }

    /// <summary>
    /// Sign the encounter. After signing no content may be changed.
    /// Only the provider who created it (or a supervisor) may sign.
    /// </summary>
    public void Sign(Guid signedBy)
    {
        if (Status == EncounterStatus.Signed)
            throw new InvalidOperationException("Encounter is already signed.");
        if (Status == EncounterStatus.Cancelled)
            throw new InvalidOperationException("Cannot sign a cancelled encounter.");

        Status     = EncounterStatus.Signed;
        SignedById = signedBy;
        SignedAt   = DateTime.UtcNow;
        Touch();
    }

    /// <summary>
    /// Create an amendment. Marks THIS encounter as Superseded and returns
    /// a new Draft encounter that is a copy of this one.
    /// </summary>
    public Encounter CreateAmendment(string amendmentReason, Guid amendedBy)
    {
        if (Status != EncounterStatus.Signed)
            throw new InvalidOperationException("Only signed encounters can be amended.");

        Status = EncounterStatus.Superseded;
        Touch();

        var amendment = new Encounter
        {
            TenantId                   = TenantId,
            PatientId                  = PatientId,
            ProviderId                 = amendedBy,
            AppointmentId              = AppointmentId,
            Type                       = Type,
            EncounterDate              = EncounterDate,
            Status                     = EncounterStatus.Draft,
            ChiefComplaint             = ChiefComplaint,
            HistoryOfPresentIllness    = HistoryOfPresentIllness,
            ReviewOfSystems            = ReviewOfSystems,
            PhysicalExamination        = PhysicalExamination,
            Assessment                 = Assessment,
            Plan                       = Plan,
            AmendedFromId              = Id,
        };
        return amendment;
    }

    public void Cancel()
    {
        if (Status == EncounterStatus.Signed)
            throw new InvalidOperationException("Cannot cancel a signed encounter. Create an amendment instead.");
        Status = EncounterStatus.Cancelled;
        Touch();
    }

    private void EnsureNotSigned()
    {
        if (Status == EncounterStatus.Signed || Status == EncounterStatus.Superseded)
            throw new InvalidOperationException(
                "This encounter is signed and cannot be modified. Create an amendment.");
    }
}
