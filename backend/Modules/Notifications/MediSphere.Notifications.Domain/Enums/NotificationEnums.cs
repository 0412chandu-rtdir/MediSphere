namespace MediSphere.Notifications.Domain.Enums;

public enum NotificationType
{
    AppointmentReminder,
    AppointmentConfirmed,
    AppointmentCancelled,
    AppointmentRescheduled,
    LabResultReady,
    PrescriptionReady,
    InvoiceIssued,
    PaymentReceived,
    EncounterSigned,
    SystemAlert,
    General
}

public enum NotificationChannel
{
    InApp,
    Email,
    Sms
}

public enum NotificationStatus
{
    Pending,
    Sent,
    Delivered,
    Read,
    Failed
}
