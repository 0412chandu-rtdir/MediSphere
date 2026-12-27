namespace MediSphere.Identity.Application.Services;

public record TokenPair(string AccessToken, string RefreshToken, DateTime ExpiresAt);

/// <summary>
/// JWT token generation contract.
/// Takes primitive inputs to avoid Application depending on Infrastructure entities.
/// </summary>
public interface IJwtService
{
    TokenPair GenerateTokens(Guid userId, string email, string firstName, string lastName, Guid? organizationId, IList<string> roles);
    bool ValidateRefreshToken(string refreshToken, out Guid userId);
}
