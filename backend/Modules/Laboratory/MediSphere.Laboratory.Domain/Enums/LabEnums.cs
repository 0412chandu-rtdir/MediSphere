namespace MediSphere.Laboratory.Domain.Enums;

public enum LabOrderStatus
{
    Ordered,
    SampleCollected,
    InProgress,
    Completed,
    Cancelled,
    PartialResults
}

public enum LabOrderPriority
{
    Routine,
    Urgent,
    Stat
}

public enum LabResultStatus
{
    Pending,
    Preliminary,
    Final,
    Corrected,
    Cancelled
}

public enum LabResultInterpretation
{
    Normal,
    Low,
    High,
    CriticalLow,
    CriticalHigh,
    Abnormal,
    Indeterminate
}

public enum SampleType
{
    Blood,
    Urine,
    Stool,
    Saliva,
    Tissue,
    CerebrospinalFluid,
    Other
}
