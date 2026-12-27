using MediSphere.Appointments.Domain.Enums;
using MediSphere.Domain;

namespace MediSphere.Appointments.Domain.Entities;

/// <summary>
/// An appointment books a patient with a provider at a specific date/time.
/// Concurrency token (RowVersion) prevents double-booking at the DB level.
/// </summary>
public class Appointment : Entity, ITenantEntity
{
    public Guid TenantId    { get; private set; }
    public Guid PatientId   { get; private set; }
    public Guid ProviderId  { get; private set; }
    public Guid LocationId  { get; private set; }

    public DateTime ScheduledStart { get; private set; }
    public DateTime ScheduledEnd   { get; private set; }
    public AppointmentType Type    { get; private set; }
    public AppointmentStatus Status { get; private set; } = AppointmentStatus.Scheduled;
    public string? ChiefComplaint  { get; private set; }
    public string? Notes           { get; private set; }

    // Cancellation
    public CancellationReason? CancellationReason { get; private set; }
    public string? CancellationNote               { get; private set; }
    public DateTime? CancelledAt                  { get; private set; }
    public Guid? CancelledBy                      { get; private set; }

    // Check-in
    public DateTime? CheckedInAt  { get; private set; }

    // EF Core concurrency token
    public byte[]? RowVersion { get; private set; }

    private Appointment() { }

    public static Appointment Book(
        Guid tenantId,
        Guid patientId,
        Guid providerId,
        Guid locationId,
        DateTime scheduledStart,
        DateTime scheduledEnd,
        AppointmentType type,
        string? chiefComplaint = null)
    {
        if (scheduledEnd <= scheduledStart)
            throw new ArgumentException("End must be after start.");

        return new Appointment
        {
            TenantId       = tenantId,
            PatientId      = patientId,
            ProviderId     = providerId,
            LocationId     = locationId,
            ScheduledStart = scheduledStart,
            ScheduledEnd   = scheduledEnd,
            Type           = type,
            ChiefComplaint = chiefComplaint?.Trim(),
        };
    }

    // ── State transitions ────────────────────────────────────────────────────
    public void Confirm()
    {
        EnsureStatus(AppointmentStatus.Scheduled);
        Status = AppointmentStatus.Confirmed;
        Touch();
    }

    public void CheckIn()
    {
        if (Status is not (AppointmentStatus.Scheduled or AppointmentStatus.Confirmed))
            throw new InvalidOperationException("Cannot check in from current status.");
        Status      = AppointmentStatus.CheckedIn;
        CheckedInAt = DateTime.UtcNow;
        Touch();
    }

    public void Start()
    {
        EnsureStatus(AppointmentStatus.CheckedIn);
        Status = AppointmentStatus.InProgress;
        Touch();
    }

    public void Complete()
    {
        if (Status is not (AppointmentStatus.InProgress or AppointmentStatus.CheckedIn))
            throw new InvalidOperationException("Cannot complete from current status.");
        Status = AppointmentStatus.Completed;
        Touch();
    }

    public void Cancel(Guid cancelledBy, CancellationReason reason, string? note = null)
    {
        if (Status is AppointmentStatus.Completed or AppointmentStatus.Cancelled)
            throw new InvalidOperationException("Cannot cancel a completed or already-cancelled appointment.");

        Status             = AppointmentStatus.Cancelled;
        CancelledBy        = cancelledBy;
        CancellationReason = reason;
        CancellationNote   = note?.Trim();
        CancelledAt        = DateTime.UtcNow;
        Touch();
    }

    public void Reschedule(DateTime newStart, DateTime newEnd, Guid rescheduledBy)
    {
        if (Status is AppointmentStatus.Completed or AppointmentStatus.Cancelled)
            throw new InvalidOperationException("Cannot reschedule a completed or cancelled appointment.");
        if (newEnd <= newStart)
            throw new ArgumentException("End must be after start.");

        ScheduledStart = newStart;
        ScheduledEnd   = newEnd;
        Status         = AppointmentStatus.Rescheduled;
        Touch();
    }

    public void MarkNoShow()
    {
        Status = AppointmentStatus.NoShow;
        Touch();
    }

    public void AddNote(string note) { Notes = note?.Trim(); Touch(); }

    private void EnsureStatus(AppointmentStatus required)
    {
        if (Status != required)
            throw new InvalidOperationException(
                $"Expected status {required}, got {Status}.");
    }
}
