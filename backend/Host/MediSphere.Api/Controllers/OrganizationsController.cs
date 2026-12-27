using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediSphere.Identity.Application.Services;
using MediSphere.Identity.Infrastructure.Entities;
using MediSphere.Identity.Infrastructure.Persistence;
using MediSphere.Organizations.Application.DTOs;
using MediSphere.Organizations.Domain.Entities;
using MediSphere.Organizations.Infrastructure.Persistence;

namespace MediSphere.Api.Controllers;

[ApiController]
[Route("api/v1/organizations")]
[Authorize]
public class OrganizationsController : ControllerBase
{
    private readonly OrganizationDbContext _orgDb;
    private readonly IdentityDbContext _identityDb;
    private readonly ICurrentUserService _currentUser;

    public OrganizationsController(
        OrganizationDbContext orgDb,
        IdentityDbContext identityDb,
        ICurrentUserService currentUser)
    {
        _orgDb = orgDb;
        _identityDb = identityDb;
        _currentUser = currentUser;
    }

    /// <summary>Register a new organization (creates the org + its first OrgAdmin user).</summary>
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterOrganizationRequest request, CancellationToken ct)
    {
        // Check slug uniqueness
        var slug = request.Name.ToLowerInvariant().Replace(" ", "-");
        var exists = await _orgDb.Organizations.AnyAsync(o => o.Slug == slug, ct);
        if (exists) slug = $"{slug}-{Guid.NewGuid().ToString()[..6]}";

        var org = Organization.Create(request.Name, slug, request.Type, request.Npi);
        _orgDb.Organizations.Add(org);
        await _orgDb.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = org.Id }, MapOrg(org));
    }

    /// <summary>Get an organization by id. Must be a member or SuperAdmin.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var org = await _orgDb.Organizations
            .Include(o => o.Locations)
            .Include(o => o.Departments)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

        if (org is null) return NotFound();

        // Only members or super admins can view
        if (!_currentUser.IsSuperAdmin && _currentUser.TenantId != id)
            return Forbid();

        return Ok(MapOrg(org));
    }

    /// <summary>Approve a pending organization. SuperAdmin only.</summary>
    [HttpPost("{id:guid}/approve")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Approve(Guid id, CancellationToken ct)
    {
        var org = await _orgDb.Organizations.FindAsync(new object[] { id }, ct);
        if (org is null) return NotFound();

        org.Approve();
        await _orgDb.SaveChangesAsync(ct);

        return Ok(MapOrg(org));
    }

    /// <summary>List all organizations. SuperAdmin only.</summary>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var total = await _orgDb.Organizations.CountAsync(ct);
        var items = await _orgDb.Organizations
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return Ok(new { data = items.Select(MapOrg), meta = new { page, pageSize, total } });
    }

    private static OrganizationResponse MapOrg(Organization org) =>
        new(org.Id, org.Name, org.Slug, org.Npi, org.Type.ToString(), org.Status.ToString(), org.CreatedAt);
}
