namespace MediSphere.Appointments.Domain.Enums;

public enum AppointmentStatus
{
    Scheduled,
    Confirmed,
    CheckedIn,
    InProgress,
    Completed,
    Cancelled,
    NoShow,
    Rescheduled,
}

public enum AppointmentType
{
    NewPatient,
    FollowUp,
    Consultation,
    RoutineCheckup,
    Urgent,
    Telehealth,
    Other,
}

public enum CancellationReason
{
    PatientRequest,
    ProviderUnavailable,
    EmergencyRescheduled,
    NoShow,
    Other,
}
