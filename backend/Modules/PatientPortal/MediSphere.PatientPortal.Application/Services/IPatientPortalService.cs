using MediSphere.Common;
using MediSphere.PatientPortal.Application.DTOs;

namespace MediSphere.PatientPortal.Application.Services;

/// <summary>
/// All methods take patientUserId -- the ID of the authenticated patient user.
/// The service resolves the PatientId from that UserId and scopes every query to it.
/// A patient can NEVER see another patient's data.
/// </summary>
public interface IPatientPortalService
{
    /// <summary>Patient's own profile + allergies + emergency contacts.</summary>
    Task<Result<PortalPatientProfile>> GetProfileAsync(Guid patientUserId, Guid tenantId, CancellationToken ct = default);

    /// <summary>Patient portal dashboard: summary counts + next appointments + active Rx.</summary>
    Task<Result<PortalDashboard>> GetDashboardAsync(Guid patientUserId, Guid tenantId, CancellationToken ct = default);

    /// <summary>Patient's appointments (past + upcoming), paged.</summary>
    Task<Result<PagedList<PortalAppointmentItem>>> GetAppointmentsAsync(
        Guid patientUserId, Guid tenantId, int page, int pageSize,
        bool upcomingOnly = false, CancellationToken ct = default);

    /// <summary>Signed encounter summaries the patient may view.</summary>
    Task<Result<PagedList<PortalEncounterSummary>>> GetEncountersAsync(
        Guid patientUserId, Guid tenantId, int page, int pageSize, CancellationToken ct = default);

    /// <summary>Full detail of one signed encounter. Draft encounters are hidden from patients.</summary>
    Task<Result<PortalEncounterDetail>> GetEncounterDetailAsync(
        Guid encounterId, Guid patientUserId, Guid tenantId, CancellationToken ct = default);

    /// <summary>Patient's active and past prescriptions.</summary>
    Task<Result<PagedList<PortalPrescriptionItem>>> GetPrescriptionsAsync(
        Guid patientUserId, Guid tenantId, int page, int pageSize, CancellationToken ct = default);
}
