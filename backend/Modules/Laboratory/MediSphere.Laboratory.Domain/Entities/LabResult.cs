using MediSphere.Common;
using MediSphere.Domain;
using MediSphere.Laboratory.Domain.Enums;

namespace MediSphere.Laboratory.Domain.Entities;

/// <summary>Result for one test item in a lab order.</summary>
public class LabResult : Entity
{
    public Guid LabOrderItemId                    { get; private set; }
    public LabResultStatus Status                 { get; private set; }
    public LabResultInterpretation Interpretation { get; private set; }

    public string? Value           { get; private set; }
    public decimal? NumericValue   { get; private set; }
    public string? Unit            { get; private set; }
    public string? ReferenceRange  { get; private set; }
    public string? Notes           { get; private set; }

    public Guid? VerifiedByProviderId { get; private set; }
    public DateTime? VerifiedAt       { get; private set; }
    public DateTime? ReportedAt       { get; private set; }

    private LabResult() { }

    public static LabResult Create(
        Guid orderItemId, string value, string? unit,
        string? referenceRange, LabResultInterpretation interpretation, string? notes = null)
    {
        return new LabResult
        {
            Id              = Guid.NewGuid(),
            LabOrderItemId  = orderItemId,
            Status          = LabResultStatus.Preliminary,
            Value           = value,
            NumericValue    = decimal.TryParse(value, out var d) ? d : null,
            Unit            = unit,
            ReferenceRange  = referenceRange,
            Interpretation  = interpretation,
            Notes           = notes,
            ReportedAt      = DateTime.UtcNow,
            CreatedAt       = DateTime.UtcNow,
            UpdatedAt       = DateTime.UtcNow
        };
    }

    public Result Verify(Guid providerId)
    {
        if (Status == LabResultStatus.Final)
            return Result.Failure("Result already finalized.");
        Status               = LabResultStatus.Final;
        VerifiedByProviderId = providerId;
        VerifiedAt           = DateTime.UtcNow;
        UpdatedAt            = DateTime.UtcNow;
        return Result.Success();
    }

    public Result Correct(string newValue, string? notes)
    {
        if (Status != LabResultStatus.Final)
            return Result.Failure("Only finalized results can be corrected.");
        Value        = newValue;
        NumericValue = decimal.TryParse(newValue, out var d) ? d : null;
        Notes        = notes;
        Status       = LabResultStatus.Corrected;
        UpdatedAt    = DateTime.UtcNow;
        return Result.Success();
    }
}
