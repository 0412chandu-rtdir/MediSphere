namespace MediSphere.ClinicalRecords.Domain.Enums;

public enum EncounterStatus
{
    Draft,
    InProgress,
    Signed,       // immutable after this point
    Amended,      // amendment created a new version; original is Superseded
    Superseded,
    Cancelled,
}

public enum EncounterType
{
    OutpatientVisit,
    InpatientAdmission,
    EmergencyVisit,
    Telehealth,
    NursingVisit,
    FollowUp,
    WellnessExam,
    Other,
}

public enum DiagnosisRole { Primary, Secondary, Differential }

public enum DiagnosisStatus { Active, Resolved, Chronic, Ruled_Out }

public enum VitalType
{
    BloodPressureSystolic,
    BloodPressureDiastolic,
    HeartRate,
    RespiratoryRate,
    Temperature,
    OxygenSaturation,
    Weight,
    Height,
    BMI,
    PainScore,
    BloodGlucose,
}

public enum NoteType { SOAP, Progress, Nursing, Discharge, Referral, Other }
