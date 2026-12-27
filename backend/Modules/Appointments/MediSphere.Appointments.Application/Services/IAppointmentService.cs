using MediSphere.Appointments.Application.DTOs;
using MediSphere.Common;

namespace MediSphere.Appointments.Application.Services;

public interface IAppointmentService
{
    Task<Result<AppointmentSummary>> BookAsync(BookAppointmentRequest request, Guid tenantId, Guid bookedBy, CancellationToken ct = default);
    Task<Result<AppointmentDetail>> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<Result<PagedList<AppointmentSummary>>> ListAsync(Guid tenantId, int page, int pageSize,
        Guid? patientId = null, Guid? providerId = null,
        DateTime? from = null, DateTime? to = null,
        string? status = null, CancellationToken ct = default);
    Task<Result> CheckInAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<Result> CompleteAsync(Guid id, Guid tenantId, CancellationToken ct = default);
    Task<Result> CancelAsync(Guid id, CancelRequest request, Guid tenantId, Guid cancelledBy, CancellationToken ct = default);
    Task<Result> RescheduleAsync(Guid id, RescheduleRequest request, Guid tenantId, Guid rescheduledBy, CancellationToken ct = default);
    Task<Result> MarkNoShowAsync(Guid id, Guid tenantId, CancellationToken ct = default);
}
