using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediSphere.Identity.Application.DTOs;
using MediSphere.Identity.Application.Services;

namespace MediSphere.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Register a new platform user (no org yet).</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var result = await _authService.RegisterAsync(request, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>Login. OrganizationId selects which org context to use.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await _authService.LoginAsync(request, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : Unauthorized(new { errors = result.Errors });
    }

    /// <summary>Exchange a refresh token for a new token pair.</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var result = await _authService.RefreshAsync(request, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : Unauthorized(new { errors = result.Errors });
    }

    /// <summary>Revoke all refresh tokens for the current user.</summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromServices] ICurrentUserService currentUser, CancellationToken ct)
    {
        await _authService.LogoutAsync(currentUser.UserId, ct);
        return NoContent();
    }

    /// <summary>Send a password reset email.</summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct)
    {
        await _authService.ForgotPasswordAsync(request, ct);
        // Always return 200 to prevent user enumeration
        return Ok(new { message = "If that email exists, a reset link has been sent." });
    }

    /// <summary>Reset password using the token from the email.</summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        var result = await _authService.ResetPasswordAsync(request, ct);
        return result.IsSuccess
            ? Ok(new { message = "Password reset successfully." })
            : BadRequest(new { errors = result.Errors });
    }
}
