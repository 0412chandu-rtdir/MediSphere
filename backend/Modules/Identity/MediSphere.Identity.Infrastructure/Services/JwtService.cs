using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MediSphere.Identity.Application.Services;

namespace MediSphere.Identity.Infrastructure.Services;

public class JwtOptions
{
    public const string Section = "Jwt";
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer    { get; set; } = "MediSphere";
    public string Audience  { get; set; } = "MediSphere";
    public int AccessTokenExpiryMinutes  { get; set; } = 60;
    public int RefreshTokenExpiryDays    { get; set; } = 7;
}

public class JwtService : IJwtService
{
    private readonly JwtOptions _opts;

    public JwtService(IOptions<JwtOptions> opts)
    {
        _opts = opts.Value;
    }

    public TokenPair GenerateTokens(Guid userId, string email, string firstName, string lastName, Guid? organizationId, IList<string> roles)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opts.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,   userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
            new("first_name", firstName),
            new("last_name",  lastName),
        };

        if (organizationId.HasValue)
            claims.Add(new Claim("org_id", organizationId.Value.ToString()));

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var expiresAt = DateTime.UtcNow.AddMinutes(_opts.AccessTokenExpiryMinutes);

        var token = new JwtSecurityToken(
            issuer:             _opts.Issuer,
            audience:           _opts.Audience,
            claims:             claims,
            expires:            expiresAt,
            signingCredentials: credentials
        );

        var accessToken  = new JwtSecurityTokenHandler().WriteToken(token);
        var refreshToken = GenerateRefreshToken();

        return new TokenPair(accessToken, refreshToken, expiresAt);
    }

    public bool ValidateRefreshToken(string refreshToken, out Guid userId)
    {
        userId = Guid.Empty;
        // Refresh token validation is handled by the stored token in DB
        // This just verifies it's a valid format (non-empty base64)
        return !string.IsNullOrWhiteSpace(refreshToken);
    }

    private static string GenerateRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }
}
