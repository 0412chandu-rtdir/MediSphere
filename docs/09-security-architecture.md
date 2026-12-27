# 09 — Security Architecture

## Authentication

- **Provider**: ASP.NET Core Identity
- **Token format**: JWT (RS256 signed)
- **Access token expiry**: 60 minutes
- **Refresh token expiry**: 7 days (stored server-side, one per session)
- **Rotation**: Refresh token rotated on every use
- **MFA**: Architecture is MFA-ready (TOTP via Authenticator apps) — enabled in Phase 2

## Password Policy

- Minimum 8 characters
- At least 1 uppercase, 1 digit, 1 special character
- Hashing: bcrypt, cost factor 12
- Account locked after 5 failed attempts (15-minute lockout)
- Password reset via time-limited signed email token (1-hour expiry)

## Authorization

Three-layer check on every request:

1. **Authentication** — JWT is valid and not expired
2. **Organization membership** — User has an active membership in the org from the JWT claim
3. **Permission check** — User's roles have the required permission for the action

```csharp
// Permission is checked via policy:
[Authorize]
[HasPermission("encounters:write")]
public async Task<IActionResult> CreateEncounter(...)
```

## Transport Security

- HTTPS enforced; HTTP redirected to HTTPS
- TLS 1.2 minimum (1.3 preferred)
- HSTS header with 1-year max-age
- Secure + SameSite=Strict cookies for refresh tokens

## Data Encryption

- **In transit**: TLS everywhere
- **At rest**: SQL Server TDE (Transparent Data Encryption)
- **PHI fields**: Consider column-level encryption for SSN, DOB in Phase 7
- **Secrets**: Environment variables or Azure Key Vault (never in appsettings.json committed to git)

## Rate Limiting

| Endpoint group | Limit |
|---|---|
| POST /auth/login | 10 req/min per IP |
| POST /auth/forgot-password | 5 req/min per IP |
| All other auth endpoints | 100 req/min per IP |
| All API endpoints | 1000 req/min per tenant |

Implementation: ASP.NET Core built-in rate limiting middleware + Redis for distributed counting.

## Input Validation

- All inputs validated with FluentValidation (backend) and Zod (frontend)
- Parameterized queries via EF Core (no raw SQL string concatenation)
- File uploads: type validation, size limit 10 MB, stored outside web root

## Audit Logging

Every write operation (create, update, delete) is captured:

```json
{
  "action": "Updated",
  "entityType": "Patient",
  "entityId": "...",
  "oldValues": { "phone": "555-1234" },
  "newValues": { "phone": "555-5678" },
  "userId": "...",
  "tenantId": "...",
  "ipAddress": "...",
  "occurredAt": "2024-01-15T10:30:00Z"
}
```

PHI access (read of Encounter, Patient) is also logged for HIPAA readiness.

**Never log**: passwords, JWT tokens, full SSN, full credit card numbers.

## Common Vulnerability Mitigations

| Vulnerability | Mitigation |
|---|---|
| SQL Injection | EF Core parameterized queries; no raw SQL |
| XSS | React escapes by default; CSP header |
| CSRF | SameSite cookies; no cookie auth for API |
| IDOR | TenantId filter + ownership check in every handler |
| Mass Assignment | DTOs with explicit properties, not `[FromBody] Entity` |
| Broken Access Control | Permission check on every endpoint |
| Sensitive data exposure | PHI not logged; HTTPS only; minimal JWT claims |

## Secrets Management

| Environment | Secret storage |
|---|---|
| Development | `appsettings.Development.json` (git-ignored) |
| CI | GitHub Actions secrets |
| Production | Azure Key Vault |

## Security Headers (via middleware)

```
Strict-Transport-Security: max-age=31536000; includeSubDomains
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
Content-Security-Policy: default-src 'self'
Referrer-Policy: no-referrer
Permissions-Policy: geolocation=(), microphone=()
```
