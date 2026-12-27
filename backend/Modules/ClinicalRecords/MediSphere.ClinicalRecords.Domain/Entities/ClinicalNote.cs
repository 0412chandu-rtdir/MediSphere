using MediSphere.ClinicalRecords.Domain.Enums;
using MediSphere.Domain;

namespace MediSphere.ClinicalRecords.Domain.Entities;

public class ClinicalNote : Entity, ITenantEntity
{
    public Guid TenantId     { get; private set; }
    public Guid EncounterId  { get; private set; }
    public NoteType NoteType { get; private set; }
    public string Content    { get; private set; } = default!;
    public Guid AuthorId     { get; private set; }

    private ClinicalNote() { }

    public static ClinicalNote Create(
        Guid encounterId, Guid tenantId,
        NoteType noteType, string content, Guid authorId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        return new ClinicalNote
        {
            EncounterId = encounterId,
            TenantId    = tenantId,
            NoteType    = noteType,
            Content     = content.Trim(),
            AuthorId    = authorId,
        };
    }
}
