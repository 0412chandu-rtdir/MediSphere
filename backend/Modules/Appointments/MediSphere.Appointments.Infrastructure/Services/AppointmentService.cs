using Microsoft.EntityFrameworkCore;
using MediSphere.Appointments.Application.DTOs;
using MediSphere.Appointments.Application.Services;
using MediSphere.Appointments.Domain.Entities;
using MediSphere.Appointments.Domain.Enums;
using MediSphere.Appointments.Infrastructure.Persistence;
using MediSphere.Common;

namespace MediSphere.Appointments.Infrastructure.Services;

public class AppointmentService : IAppointmentService
{
    private readonly AppointmentDbContext _db;

    public AppointmentService(AppointmentDbContext db) => _db = db;

    public async Task<Result<AppointmentSummary>> BookAsync(
        BookAppointmentRequest req, Guid tenantId, Guid bookedBy, CancellationToken ct = default)
    {
        // Server-side overlap check: same provider, overlapping time, not cancelled
        var overlap = await _db.Appointments.AnyAsync(a =>
            a.TenantId == tenantId &&
            a.ProviderId == req.ProviderId &&
            a.Status != AppointmentStatus.Cancelled &&
            a.ScheduledStart < req.ScheduledEnd &&
            a.ScheduledEnd   > req.ScheduledStart, ct);

        if (overlap)
            return Result<AppointmentSummary>.Failure(
                "The provider already has an appointment during this time slot.");

        var appointment = Appointment.Book(
            tenantId, req.PatientId, req.ProviderId, req.LocationId,
            req.ScheduledStart, req.ScheduledEnd,
            req.Type, req.ChiefComplaint);

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync(ct);

        return Result<AppointmentSummary>.Success(ToSummary(appointment));
    }

    public async Task<Result<AppointmentDetail>> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var appt = await _db.Appointments
            .FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId, ct);

        return appt is null
            ? Result<AppointmentDetail>.Failure("Appointment not found.")
            : Result<AppointmentDetail>.Success(ToDetail(appt));
    }

    public async Task<Result<PagedList<AppointmentSummary>>> ListAsync(
        Guid tenantId, int page, int pageSize,
        Guid? patientId, Guid? providerId,
        DateTime? from, DateTime? to, string? status,
        CancellationToken ct = default)
    {
        var q = _db.Appointments.Where(a => a.TenantId == tenantId);

        if (patientId.HasValue)  q = q.Where(a => a.PatientId  == patientId);
        if (providerId.HasValue) q = q.Where(a => a.ProviderId == providerId);
        if (from.HasValue)       q = q.Where(a => a.ScheduledStart >= from);
        if (to.HasValue)         q = q.Where(a => a.ScheduledStart <= to);
        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<AppointmentStatus>(status, true, out var statusEnum))
            q = q.Where(a => a.Status == statusEnum);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderBy(a => a.ScheduledStart)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return Result<PagedList<AppointmentSummary>>.Success(
            new PagedList<AppointmentSummary>(items.Select(ToSummary).ToList(), total, page, pageSize));
    }

    public async Task<Result> CheckInAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var appt = await GetAppointment(id, tenantId, ct);
        if (appt is null) return Result.Failure("Appointment not found.");
        try { appt.CheckIn(); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> CompleteAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var appt = await GetAppointment(id, tenantId, ct);
        if (appt is null) return Result.Failure("Appointment not found.");
        try { appt.Complete(); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> CancelAsync(Guid id, CancelRequest req,
        Guid tenantId, Guid cancelledBy, CancellationToken ct = default)
    {
        var appt = await GetAppointment(id, tenantId, ct);
        if (appt is null) return Result.Failure("Appointment not found.");
        try { appt.Cancel(cancelledBy, req.Reason, req.Note); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> RescheduleAsync(Guid id, RescheduleRequest req,
        Guid tenantId, Guid rescheduledBy, CancellationToken ct = default)
    {
        var appt = await GetAppointment(id, tenantId, ct);
        if (appt is null) return Result.Failure("Appointment not found.");

        // Check overlap at new time (exclude this appointment)
        var overlap = await _db.Appointments.AnyAsync(a =>
            a.Id != id &&
            a.TenantId == tenantId &&
            a.ProviderId == appt.ProviderId &&
            a.Status != AppointmentStatus.Cancelled &&
            a.ScheduledStart < req.NewEnd &&
            a.ScheduledEnd   > req.NewStart, ct);

        if (overlap)
            return Result.Failure("The provider already has an appointment during this time slot.");

        try { appt.Reschedule(req.NewStart, req.NewEnd, rescheduledBy); }
        catch (Exception ex) { return Result.Failure(ex.Message); }

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> MarkNoShowAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var appt = await GetAppointment(id, tenantId, ct);
        if (appt is null) return Result.Failure("Appointment not found.");
        appt.MarkNoShow();
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    private Task<Appointment?> GetAppointment(Guid id, Guid tenantId, CancellationToken ct)
        => _db.Appointments.FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId, ct);

    // ── Mappers ───────────────────────────────────────────────────────────────
    private static AppointmentSummary ToSummary(Appointment a) => new(
        a.Id, a.PatientId, "(patient)",
        a.ProviderId, "(provider)",
        a.ScheduledStart, a.ScheduledEnd,
        a.Type.ToString(), a.Status.ToString(),
        a.ChiefComplaint, a.CreatedAt);

    private static AppointmentDetail ToDetail(Appointment a) => new(
        a.Id, a.TenantId,
        a.PatientId, "(patient)", "(mrn)",
        a.ProviderId, "(provider)", null,
        a.LocationId,
        a.ScheduledStart, a.ScheduledEnd,
        a.Type.ToString(), a.Status.ToString(),
        a.ChiefComplaint, a.Notes, a.CheckedInAt,
        a.CancellationReason?.ToString(), a.CancellationNote, a.CancelledAt,
        a.CreatedAt, a.UpdatedAt);
}
