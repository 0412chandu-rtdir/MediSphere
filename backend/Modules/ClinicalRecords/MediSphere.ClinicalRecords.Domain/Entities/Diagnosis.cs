using MediSphere.ClinicalRecords.Domain.Enums;
using MediSphere.Domain;

namespace MediSphere.ClinicalRecords.Domain.Entities;

/// <summary>ICD-10-CM coded diagnosis attached to an encounter.</summary>
public class Diagnosis : Entity, ITenantEntity
{
    public Guid TenantId       { get; private set; }
    public Guid EncounterId    { get; private set; }
    public string Icd10Code    { get; private set; } = default!;
    public string Description  { get; private set; } = default!;
    public DiagnosisRole Role  { get; private set; }
    public DiagnosisStatus DiagnosisStatus { get; private set; }
    public Guid AddedById      { get; private set; }
    public string? Notes       { get; private set; }

    private Diagnosis() { }

    public static Diagnosis Create(
        Guid encounterId, Guid tenantId,
        string icd10Code, string description,
        DiagnosisRole role, DiagnosisStatus status, Guid addedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(icd10Code);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        return new Diagnosis
        {
            EncounterId       = encounterId,
            TenantId          = tenantId,
            Icd10Code         = icd10Code.Trim().ToUpper(),
            Description       = description.Trim(),
            Role              = role,
            DiagnosisStatus   = status,
            AddedById         = addedBy,
        };
    }

    public void AddNote(string note) { Notes = note?.Trim(); Touch(); }

    public void UpdateStatus(DiagnosisStatus status) { DiagnosisStatus = status; Touch(); }
}
