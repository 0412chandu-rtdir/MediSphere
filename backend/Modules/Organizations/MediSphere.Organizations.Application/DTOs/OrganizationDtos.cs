using System.ComponentModel.DataAnnotations;
using MediSphere.Organizations.Domain.Enums;

namespace MediSphere.Organizations.Application.DTOs;

public record RegisterOrganizationRequest(
    [Required, MinLength(2)] string Name,
    [Required] OrganizationType Type,
    string? Npi,
    // First admin user
    [Required] string AdminFirstName,
    [Required] string AdminLastName,
    [Required, EmailAddress] string AdminEmail,
    [Required, MinLength(8)] string AdminPassword
);

public record OrganizationResponse(
    Guid Id,
    string Name,
    string Slug,
    string? Npi,
    string Type,
    string Status,
    DateTime CreatedAt
);

public record ApproveOrganizationRequest(Guid OrganizationId);

public record InviteStaffRequest(
    [Required, EmailAddress] string Email,
    [Required] string FirstName,
    [Required] string LastName,
    [Required] string RoleName
);
