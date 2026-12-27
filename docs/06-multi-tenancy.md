# 06 — Multi-Tenancy

## Strategy: Shared Database, Shared Schema

Every tenant-scoped table has a `TenantId` column that maps to `Organizations.Id`.

**Why this approach:**
- Simplest to implement and reason about
- Single deployment, single backup, single migration
- Tenant isolation enforced by EF Core query filters (not by DB credentials)
- Can upgrade to separate schemas or databases per tenant later without changing domain logic

---

## Tenant Resolution Flow

```
JWT token arrives
  → AuthenticationMiddleware validates signature and expiry
  → TenantResolutionMiddleware:
      1. Read OrganizationId from token claim (org_id)
      2. Query Memberships: WHERE UserId = {userId} AND OrganizationId = {orgId} AND Status = Active
      3. If no active membership found → 403 Forbidden
      4. Set ICurrentTenantService.TenantId = {orgId}
      5. Set ICurrentUserService.UserId = {userId}, Roles = [...]

Controller / Handler runs
  → EF Core query filters automatically append WHERE TenantId = {tenantId} to every query
```

**Critical rule:** TenantId is NEVER read from the request body. Always from the authenticated membership.

---

## EF Core Global Query Filters

Every tenant-scoped entity implements `ITenantEntity`:

```csharp
public interface ITenantEntity
{
    Guid TenantId { get; }
}
```

The `MediSphereDbContext` base registers a filter for every `ITenantEntity`:

```csharp
// In OnModelCreating:
foreach (var entityType in modelBuilder.Model.GetEntityTypes())
{
    if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
    {
        modelBuilder.Entity(entityType.ClrType)
            .HasQueryFilter(e => EF.Property<Guid>(e, "TenantId") == _currentTenant.TenantId);
    }
}
```

---

## Cross-Tenant Access Prevention

| Threat | Mitigation |
|---|---|
| User passes another org's TenantId in body | TenantId resolved from JWT claim, never from request body |
| User switches org without re-authenticating | Re-authentication required; org_id claim is set at login |
| Background job processes wrong tenant | Every background job receives TenantId explicitly and sets it on ICurrentTenantService |
| Admin user queries across tenants | SuperAdmin queries run with filter DISABLED through explicit override with audit log |

---

## Tenant-Aware Unique Constraints

Fields that are unique per tenant, not globally:

| Table | Unique Constraint |
|---|---|
| Patients | (TenantId, Mrn) |
| Invoices | (TenantId, InvoiceNumber) |
| Departments | (TenantId, Code) |

---

## Architecture Tests for Tenant Isolation

```csharp
// NetArchTest: Every class implementing ITenantEntity must be in a Modules/ namespace
// Integration test: Seed two tenants, log in as Tenant A, verify Tenant B's patients return 0 rows
```

---

## Organization Onboarding Flow

```
1. User submits OrganizationRegistration form
   → Organization created with Status = Pending
   → User gets OrgAdmin membership in Status = Pending

2. SuperAdmin approves
   → Organization.Status = Active
   → Membership.Status = Active
   → Welcome email sent with login link

3. OrgAdmin completes setup (locations, departments)
4. OrgAdmin invites staff
   → Invitation token (24h expiry) sent by email
   → Invitee registers → Membership created
```

---

## Multi-Organization Users

A single `User` can be a member of multiple organizations (e.g., a doctor who works at two clinics).

- Each login request specifies which organization to log into (`organizationId` in login body)
- JWT claim `org_id` contains the selected organization's Id
- Switching organizations requires a new login (new JWT)
