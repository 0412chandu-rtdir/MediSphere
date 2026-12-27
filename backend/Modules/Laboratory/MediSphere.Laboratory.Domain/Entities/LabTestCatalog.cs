using MediSphere.Domain;
using MediSphere.Laboratory.Domain.Enums;

namespace MediSphere.Laboratory.Domain.Entities;

/// <summary>Master catalog of available lab tests (tenant-agnostic).</summary>
public class LabTestCatalog : Entity
{
    public string Code        { get; private set; } = default!;
    public string Name        { get; private set; } = default!;
    public string? Description { get; private set; }
    public SampleType SampleType { get; private set; }
    public string? Unit        { get; private set; }   // e.g. "mg/dL"
    public decimal? ReferenceMin { get; private set; }
    public decimal? ReferenceMax { get; private set; }
    public decimal Price       { get; private set; }
    public bool IsActive       { get; private set; } = true;

    private LabTestCatalog() { }

    public static LabTestCatalog Create(
        string code, string name, SampleType sampleType,
        decimal price, string? unit = null,
        decimal? refMin = null, decimal? refMax = null,
        string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return new LabTestCatalog
        {
            Id = Guid.NewGuid(), Code = code, Name = name,
            SampleType = sampleType, Price = price,
            Unit = unit, ReferenceMin = refMin, ReferenceMax = refMax,
            Description = description,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
    }

    public void Deactivate() { IsActive = false; UpdatedAt = DateTime.UtcNow; }
}
