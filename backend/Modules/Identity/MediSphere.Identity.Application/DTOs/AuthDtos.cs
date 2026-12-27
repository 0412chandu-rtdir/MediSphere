using System.ComponentModel.DataAnnotations;

namespace MediSphere.Identity.Application.DTOs;

public record RegisterRequest(
    [Required] string Email,
    [Required] string Password,
    [Required] string FirstName,
    [Required] string LastName
);

public record LoginRequest(
    [Required] string Email,
    [Required] string Password,
    Guid? OrganizationId = null   // which org to log into; null = first active membership
);

public record RefreshTokenRequest([Required] string RefreshToken);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User,
    OrganizationContextDto? Organization
);

public record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    List<string> Roles
);

public record OrganizationContextDto(
    Guid OrganizationId,
    string OrganizationName,
    string OrganizationSlug,
    List<string> Roles
);

public record ForgotPasswordRequest([Required] string Email);
public record ResetPasswordRequest([Required] string Token, [Required] string Email, [Required] string NewPassword);
