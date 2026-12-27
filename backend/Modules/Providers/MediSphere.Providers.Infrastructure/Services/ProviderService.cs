using Microsoft.EntityFrameworkCore;
using MediSphere.Common;
using MediSphere.Providers.Application.DTOs;
using MediSphere.Providers.Application.Services;
using MediSphere.Providers.Domain.Entities;
using MediSphere.Providers.Infrastructure.Persistence;

namespace MediSphere.Providers.Infrastructure.Services;

public class ProviderService : IProviderService
{
    private readonly ProviderDbContext _db;

    public ProviderService(ProviderDbContext db) => _db = db;

    public async Task<Result<ProviderSummary>> CreateAsync(
        CreateProviderRequest req, Guid tenantId, CancellationToken ct = default)
    {
        // Prevent duplicate UserId in same org
        var exists = await _db.Providers.AnyAsync(
            p => p.TenantId == tenantId && p.UserId == req.UserId, ct);
        if (exists)
            return Result<ProviderSummary>.Failure("A provider profile already exists for this user in this organization.");

        var provider = Provider.Create(
            tenantId, req.UserId, req.DepartmentId,
            req.FirstName, req.LastName, req.Type,
            req.Npi, req.Specialization, req.MiddleName);

        provider.UpdateProfile(req.FirstName, req.LastName, req.Specialization,
            req.SubSpecialization, req.Bio, req.Npi, req.LicenseNumber, req.MiddleName);

        _db.Providers.Add(provider);
        await _db.SaveChangesAsync(ct);

        return Result<ProviderSummary>.Success(ToSummary(provider));
    }

    public async Task<Result<ProviderDetail>> GetByIdAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var provider = await _db.Providers
            .Include(p => p.Schedules)
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct);

        return provider is null
            ? Result<ProviderDetail>.Failure("Provider not found.")
            : Result<ProviderDetail>.Success(ToDetail(provider));
    }

    public async Task<Result<ProviderDetail>> UpdateAsync(
        Guid id, UpdateProviderRequest req, Guid tenantId, CancellationToken ct = default)
    {
        var provider = await _db.Providers
            .Include(p => p.Schedules)
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct);

        if (provider is null) return Result<ProviderDetail>.Failure("Provider not found.");

        provider.UpdateProfile(req.FirstName, req.LastName, req.Specialization,
            req.SubSpecialization, req.Bio, req.Npi, req.LicenseNumber, req.MiddleName);

        await _db.SaveChangesAsync(ct);
        return Result<ProviderDetail>.Success(ToDetail(provider));
    }

    public async Task<Result<PagedList<ProviderSummary>>> ListAsync(
        int page, int pageSize, Guid tenantId, CancellationToken ct = default)
    {
        var q = _db.Providers.Where(p => p.TenantId == tenantId);
        var total = await q.CountAsync(ct);
        var items = await q
            .OrderBy(p => p.LastName).ThenBy(p => p.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return Result<PagedList<ProviderSummary>>.Success(
            new PagedList<ProviderSummary>(items.Select(ToSummary).ToList(), total, page, pageSize));
    }

    public async Task<Result<ScheduleResponse>> AddScheduleAsync(
        Guid providerId, AddScheduleRequest req, Guid tenantId, CancellationToken ct = default)
    {
        var provider = await _db.Providers
            .Include(p => p.Schedules)
            .FirstOrDefaultAsync(p => p.Id == providerId && p.TenantId == tenantId, ct);

        if (provider is null) return Result<ScheduleResponse>.Failure("Provider not found.");

        var schedule = provider.AddScheduleSlot(req.DayOfWeek, req.StartTime, req.EndTime, req.SlotDurationMinutes);
        await _db.SaveChangesAsync(ct);

        return Result<ScheduleResponse>.Success(new ScheduleResponse(
            schedule.Id, schedule.DayOfWeek.ToString(),
            schedule.StartTime.ToString("HH:mm"),
            schedule.EndTime.ToString("HH:mm"),
            schedule.SlotDurationMinutes, schedule.IsActive));
    }

    public async Task<Result<IEnumerable<AvailableSlot>>> GetAvailableSlotsAsync(
        Guid providerId, DateOnly date, Guid tenantId, CancellationToken ct = default)
    {
        var provider = await _db.Providers
            .Include(p => p.Schedules.Where(s => s.IsActive))
            .FirstOrDefaultAsync(p => p.Id == providerId && p.TenantId == tenantId, ct);

        if (provider is null) return Result<IEnumerable<AvailableSlot>>.Failure("Provider not found.");

        var daySchedules = provider.Schedules
            .Where(s => s.DayOfWeek == date.DayOfWeek)
            .ToList();

        // Get already-booked appointments for this provider on this date
        // (queried from AppointmentDbContext -- for now return raw slots)
        var slots = new List<AvailableSlot>();
        foreach (var sched in daySchedules)
        {
            var current = date.ToDateTime(sched.StartTime, DateTimeKind.Utc);
            var end     = date.ToDateTime(sched.EndTime,   DateTimeKind.Utc);
            while (current.AddMinutes(sched.SlotDurationMinutes) <= end)
            {
                slots.Add(new AvailableSlot(current, current.AddMinutes(sched.SlotDurationMinutes)));
                current = current.AddMinutes(sched.SlotDurationMinutes);
            }
        }

        return Result<IEnumerable<AvailableSlot>>.Success(slots);
    }

    public async Task<Result> DeactivateAsync(Guid id, Guid tenantId, CancellationToken ct = default)
    {
        var provider = await _db.Providers.FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct);
        if (provider is null) return Result.Failure("Provider not found.");
        provider.Deactivate();
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    // ── Mappers ───────────────────────────────────────────────────────────────
    private static ProviderSummary ToSummary(Provider p) => new(
        p.Id, p.FullName, p.FirstName, p.LastName,
        p.Specialization, p.Type.ToString(), p.Status.ToString(),
        p.Npi, p.DepartmentId, p.CreatedAt);

    private static ProviderDetail ToDetail(Provider p) => new(
        p.Id, p.UserId, p.DepartmentId,
        p.FirstName, p.LastName, p.MiddleName, p.FullName,
        p.Type.ToString(), p.Status.ToString(),
        p.Npi, p.LicenseNumber, p.Specialization, p.SubSpecialization, p.Bio,
        p.Schedules.Select(s => new ScheduleResponse(
            s.Id, s.DayOfWeek.ToString(),
            s.StartTime.ToString("HH:mm"), s.EndTime.ToString("HH:mm"),
            s.SlotDurationMinutes, s.IsActive)),
        p.CreatedAt, p.UpdatedAt);
}
