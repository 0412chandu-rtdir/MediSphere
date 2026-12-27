using MediSphere.Domain;

namespace MediSphere.Providers.Domain.Entities;

/// <summary>Weekly recurring availability block for a provider.</summary>
public class ProviderSchedule : Entity, ITenantEntity
{
    public Guid TenantId    { get; private set; }
    public Guid ProviderId  { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public TimeOnly StartTime  { get; private set; }
    public TimeOnly EndTime    { get; private set; }
    public int SlotDurationMinutes { get; private set; }
    public bool IsActive    { get; private set; } = true;

    private ProviderSchedule() { }

    public static ProviderSchedule Create(
        Guid providerId, Guid tenantId,
        DayOfWeek day, TimeOnly start, TimeOnly end,
        int slotDurationMinutes)
    {
        if (end <= start)
            throw new ArgumentException("End time must be after start time.");

        return new ProviderSchedule
        {
            ProviderId           = providerId,
            TenantId             = tenantId,
            DayOfWeek            = day,
            StartTime            = start,
            EndTime              = end,
            SlotDurationMinutes  = slotDurationMinutes,
        };
    }

    public void Deactivate() { IsActive = false; Touch(); }
}
