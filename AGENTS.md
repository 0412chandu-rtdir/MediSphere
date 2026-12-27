# AGENTS.md — MediSphere AI Agent Instructions

This file tells any AI coding agent (Kiro, Copilot, Cursor, etc.) how to work in this repository.

---

## Repository Identity

- **Project**: MediSphere — Multi-tenant Healthcare SaaS
- **Backend root**: `backend/`
- **Frontend root**: `frontend/`
- **Docs root**: `docs/`

---

## Mandatory Rules

1. **Never trust frontend TenantId.** Always resolve tenant from the authenticated user's organization membership.
2. **Never expose EF Core entities as API responses.** Always map to DTOs.
3. **Never put business logic in controllers.** Use command/query handlers in the Application layer.
4. **Never silently overwrite a signed clinical encounter.** Create an amendment record instead.
5. **Never store secrets in code.** Use environment variables or `appsettings.Development.json` (git-ignored).
6. **Never use real patient data.** All seed data must be synthetic.
7. **Never claim HIPAA compliance.** Document readiness gaps instead.

---

## Architecture Rules

- Backend: Modular Monolith with Clean Architecture (Domain → Application → Infrastructure → API)
- Each module lives in `backend/Modules/<ModuleName>/`
- Cross-module communication: internal C# interfaces only (no HTTP between modules)
- Multi-tenancy: global EF Core query filters on every `ITenantEntity`
- Auth: ASP.NET Core Identity + JWT Bearer tokens

---

## Code Style

### C#
- Use `record` types for DTOs and value objects
- Use `Result<T>` from `BuildingBlocks/MediSphere.Common` for all handler returns
- Validators go in the Application layer with FluentValidation
- Use `ICurrentUserService` to get the authenticated user's Id and TenantId
- Serilog for logging — never log passwords, tokens, or PHI

### TypeScript / React
- Strict TypeScript (`strict: true`)
- TanStack Query for all server state
- React Hook Form + Zod for all forms
- Design system components from `frontend/src/components/` only
- No inline styles — Tailwind classes only

---

## Before Opening a PR

1. Run `dotnet build` from `backend/` — zero errors
2. Run `dotnet test` from `tests/` — all pass
3. Run `npm run build` from `frontend/` — zero errors
4. Run `npm run lint` from `frontend/` — zero warnings
5. Update `docs/15-development-decisions.md` for any architectural change

---

## Sensitive Files — Do Not Edit

- `backend/Host/MediSphere.Api/appsettings.json` — keep secrets in `appsettings.Development.json`
- `.github/workflows/` — CI/CD pipeline; changes need explicit review

---

## Module Ownership Map

| Module | Backend path | Frontend path |
|---|---|---|
| Identity / Auth | `Modules/Identity/` | `features/auth/` |
| Organizations | `Modules/Organizations/` | `features/settings/` |
| Patients | `Modules/Patients/` | `features/patients/` |
| Providers | `Modules/Providers/` | `features/providers/` |
| Appointments | `Modules/Appointments/` | `features/appointments/` |
| Clinical Records | `Modules/ClinicalRecords/` | `features/clinical/` |
| Prescriptions | `Modules/Prescriptions/` | `features/prescriptions/` |
| Laboratory | `Modules/Laboratory/` | `features/laboratory/` |
| Billing | `Modules/Billing/` | `features/billing/` |
| Notifications | `Modules/Notifications/` | `features/notifications/` |
| Audit | `Modules/Audit/` | (read-only audit log in settings) |
