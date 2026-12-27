using MediSphere.Domain;
using MediSphere.Providers.Domain.Enums;

namespace MediSphere.Providers.Domain.Entities;

/// <summary>
/// A healthcare provider (doctor, nurse, etc.) at an organization.
/// UserId links back to the Identity module's ApplicationUser.
/// </summary>
public class Provider : Entity, ITenantEntity
{
    public Guid TenantId     { get; private set; }
    public Guid UserId       { get; private set; }
    public Guid DepartmentId { get; private set; }

    public string FirstName    { get; private set; } = default!;
    public string LastName     { get; private set; } = default!;
    public string? MiddleName  { get; private set; }
    public string? Npi         { get; private set; }   // National Provider Identifier
    public string? LicenseNumber { get; private set; }
    public string? Specialization { get; private set; }
    public string? SubSpecialization { get; private set; }
    public string? Bio         { get; private set; }
    public ProviderType Type   { get; private set; }
    public ProviderStatus Status { get; private set; } = ProviderStatus.Active;

    // ── Navigation ────────────────────────────────────────────────────────────
    private readonly List<ProviderSchedule> _schedules = new();
    public IReadOnlyList<ProviderSchedule> Schedules => _schedules.AsReadOnly();

    private Provider() { }

    public static Provider Create(
        Guid tenantId, Guid userId, Guid departmentId,
        string firstName, string lastName, ProviderType type,
        string? npi = null, string? specialization = null, string? middleName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

        return new Provider
        {
            TenantId       = tenantId,
            UserId         = userId,
            DepartmentId   = departmentId,
            FirstName      = firstName.Trim(),
            LastName       = lastName.Trim(),
            MiddleName     = middleName?.Trim(),
            Type           = type,
            Npi            = npi?.Trim(),
            Specialization = specialization?.Trim(),
        };
    }

    public void UpdateProfile(string firstName, string lastName, string? specialization,
        string? subSpecialization, string? bio, string? npi, string? license, string? middleName = null)
    {
        FirstName          = firstName.Trim();
        LastName           = lastName.Trim();
        MiddleName         = middleName?.Trim();
        Specialization     = specialization?.Trim();
        SubSpecialization  = subSpecialization?.Trim();
        Bio                = bio?.Trim();
        Npi                = npi?.Trim();
        LicenseNumber      = license?.Trim();
        Touch();
    }

    public void Deactivate() { Status = ProviderStatus.Inactive; Touch(); }
    public void PutOnLeave()  { Status = ProviderStatus.OnLeave;  Touch(); }
    public void Activate()    { Status = ProviderStatus.Active;   Touch(); }

    public ProviderSchedule AddScheduleSlot(global::System.DayOfWeek day, TimeOnly start, TimeOnly end, int slotDurationMinutes = 30)
    {
        var slot = ProviderSchedule.Create(Id, TenantId, day, start, end, slotDurationMinutes);
        _schedules.Add(slot);
        Touch();
        return slot;
    }

    public string FullName => $"Dr. {FirstName} {LastName}";
}
