using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MediSphere.Common;
using MediSphere.Identity.Application.DTOs;
using MediSphere.Identity.Application.Services;
using MediSphere.Identity.Infrastructure.Entities;
using MediSphere.Identity.Infrastructure.Persistence;

namespace MediSphere.Identity.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;
    private readonly IdentityDbContext _db;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,
        IdentityDbContext db)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _db = db;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var existing = await _userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
            return Result<AuthResponse>.Failure("An account with this email already exists.");

        var user = ApplicationUser.Create(request.Email, request.FirstName, request.LastName);
        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            return Result<AuthResponse>.Failure(result.Errors.Select(e => e.Description).ToList());

        var tokens = _jwtService.GenerateTokens(user.Id, user.Email!, user.FirstName, user.LastName, null, new List<string>());

        await StoreRefreshTokenAsync(user.Id, tokens.RefreshToken, ct);

        return Result<AuthResponse>.Success(new AuthResponse(
            tokens.AccessToken,
            tokens.RefreshToken,
            tokens.ExpiresAt,
            MapUser(user, new List<string>()),
            null
        ));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return Result<AuthResponse>.Failure("Invalid email or password.");

        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordValid)
            return Result<AuthResponse>.Failure("Invalid email or password.");

        if (user.Status == MediSphere.Identity.Domain.Enums.UserStatus.Inactive)
            return Result<AuthResponse>.Failure("Your account has been deactivated. Contact your administrator.");

        // Resolve organization context
        Guid? organizationId = request.OrganizationId;
        OrganizationContextDto? orgContext = null;
        var roles = new List<string>();

        if (organizationId.HasValue)
        {
            var memberships = await _db.Memberships
                .Where(m => m.UserId == user.Id
                         && m.OrganizationId == organizationId.Value
                         && m.Status == MembershipStatus.Active)
                .ToListAsync(ct);

            if (!memberships.Any())
                return Result<AuthResponse>.Failure("You are not a member of this organization.");

            roles = memberships.Select(m => m.RoleName).ToList();
        }

        // Platform super admins always get their role
        var userRoles = await _userManager.GetRolesAsync(user);
        roles.AddRange(userRoles.Where(r => r == ApplicationRole.Names.SuperAdmin));
        roles = roles.Distinct().ToList();

        var tokens = _jwtService.GenerateTokens(user.Id, user.Email!, user.FirstName, user.LastName, organizationId, roles);
        await StoreRefreshTokenAsync(user.Id, tokens.RefreshToken, ct);

        return Result<AuthResponse>.Success(new AuthResponse(
            tokens.AccessToken,
            tokens.RefreshToken,
            tokens.ExpiresAt,
            MapUser(user, roles),
            orgContext
        ));
    }

    public async Task<Result<AuthResponse>> RefreshAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var stored = await _db.Set<RefreshToken>()
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == request.RefreshToken && !r.IsRevoked && r.ExpiresAt > DateTime.UtcNow, ct);

        if (stored is null)
            return Result<AuthResponse>.Failure("Invalid or expired refresh token.");

        // Revoke old token (rotation)
        stored.Revoke();
        _db.Update(stored);

        var roles = await _userManager.GetRolesAsync(stored.User!);
        var tokens = _jwtService.GenerateTokens(stored.User!.Id, stored.User!.Email!, stored.User!.FirstName, stored.User!.LastName, stored.OrganizationId, roles.ToList());
        await StoreRefreshTokenAsync(stored.User!.Id, tokens.RefreshToken, ct, stored.OrganizationId);

        await _db.SaveChangesAsync(ct);

        return Result<AuthResponse>.Success(new AuthResponse(
            tokens.AccessToken,
            tokens.RefreshToken,
            tokens.ExpiresAt,
            MapUser(stored.User!, roles.ToList()),
            null
        ));
    }

    public async Task<Result> LogoutAsync(Guid userId, CancellationToken ct = default)
    {
        var tokens = await _db.Set<RefreshToken>()
            .Where(t => t.UserId == userId && !t.IsRevoked)
            .ToListAsync(ct);

        foreach (var token in tokens)
            token.Revoke();

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default)
    {
        // TODO Phase 7: send real email via IEmailService
        return Task.FromResult(Result.Success());
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null) return Result.Failure("Invalid request.");

        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
            return Result.Failure(result.Errors.Select(e => e.Description).ToList());

        return Result.Success();
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private async Task StoreRefreshTokenAsync(Guid userId, string token, CancellationToken ct, Guid? orgId = null)
    {
        var rt = new RefreshToken
        {
            Id             = Guid.NewGuid(),
            Token          = token,
            UserId         = userId,
            OrganizationId = orgId,
            ExpiresAt      = DateTime.UtcNow.AddDays(7),
        };
        await _db.Set<RefreshToken>().AddAsync(rt, ct);
        await _db.SaveChangesAsync(ct);
    }

    private static UserDto MapUser(ApplicationUser user, IList<string> roles) =>
        new(user.Id, user.Email!, user.FirstName, user.LastName, user.FullName, roles.ToList());
}
