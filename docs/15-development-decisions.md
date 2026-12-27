# 15 — Development Decisions (ADR Log)

Architecture Decision Records. Each entry records what was decided, why, and what was rejected.

---

## ADR-001: Modular Monolith over Microservices

**Date**: 2024-12  
**Status**: Accepted

**Decision**: Build as a Modular Monolith, not microservices.

**Reason**:
- This is a learning project; microservices operational complexity (k8s, service mesh, distributed tracing) would obscure the domain learning
- Module boundaries are enforced at compile time — same discipline, no network overhead
- Can be extracted to microservices later without changing domain interfaces

**Rejected**: Microservices (too complex for learning), simple layered monolith (no module boundaries)

---

## ADR-002: Shared Database with TenantId Column

**Date**: 2024-12  
**Status**: Accepted

**Decision**: Single SQL Server database, all tenant-scoped tables have a `TenantId` column. Isolation enforced by EF Core global query filters.

**Reason**:
- Simplest to implement and reason about
- Single migration path
- Architecture tests verify no filter bypass

**Rejected**: Separate database per tenant (complex provisioning), separate schema per tenant (complex migrations)

---

## ADR-003: ASP.NET Core Identity + JWT Bearer

**Date**: 2024-12  
**Status**: Accepted

**Decision**: Use ASP.NET Core Identity for user management. Issue JWT access tokens (60min) + refresh tokens (7 days, stored server-side).

**Reason**:
- Industry standard for .NET APIs
- MFA-ready (TOTP can be added in Phase 2)
- Stateless API — horizontally scalable

**Rejected**: Session cookies (stateful, harder to scale), Auth0/external IdP (adds vendor dependency to learning project)

---

## ADR-004: EF Core Code-First Migrations

**Date**: 2024-12  
**Status**: Accepted

**Decision**: Entity Framework Core, Code-First, with explicit migrations.

**Reason**:
- Native .NET ORM with best tooling
- Migrations are version-controlled alongside code
- Global query filters for multi-tenancy built-in

**Rejected**: Dapper (requires raw SQL, harder for multi-tenancy), NHibernate (less idiomatic in .NET modern)

---

## ADR-005: MediatR for Command/Query Separation

**Date**: 2024-12  
**Status**: Accepted

**Decision**: Use MediatR to implement CQRS-lite pattern. Commands and queries are separate handler classes.

**Reason**:
- Keeps controllers thin (just parse + dispatch)
- Pipeline behaviors for cross-cutting concerns (validation, logging, auth)
- Each use case is a self-contained class — easy to test

**Rejected**: Service classes (grow too large), direct controller logic (untestable)

---

## ADR-006: Result<T> Pattern for Handler Returns

**Date**: 2024-12  
**Status**: Accepted

**Decision**: All command/query handlers return `Result<T>` instead of throwing exceptions for expected failures.

**Reason**:
- Explicit error handling at call sites
- Controllers map `Result<T>` to appropriate HTTP status codes
- Domain exceptions still thrown for unexpected failures

---

## ADR-007: Signed Encounters Are Immutable

**Date**: 2024-12  
**Status**: Accepted

**Decision**: Once a clinical encounter is signed, it cannot be edited. Changes create an `EncounterAmendment` record that links to the original.

**Reason**:
- Clinical and legal requirement (HIPAA audit trail)
- Original record preserved for medico-legal purposes
- EHR best practice

---

## ADR-008: TanStack Query for Frontend Server State

**Date**: 2024-12  
**Status**: Accepted

**Decision**: Use TanStack Query (React Query) for all API data fetching, caching, and synchronization.

**Reason**:
- Best-in-class server state management
- Built-in loading/error states, background refetch, optimistic updates
- Avoids prop drilling and Redux boilerplate for server data

**Rejected**: Redux Toolkit Query (heavier, more boilerplate), SWR (less features), raw useEffect (error-prone)

---

## ADR-009: Tailwind CSS for Styling

**Date**: 2024-12  
**Status**: Accepted

**Decision**: Tailwind CSS utility classes with a custom design token configuration.

**Reason**:
- Consistent design system through shared tokens
- No CSS specificity wars
- Fast iteration

**Rejected**: CSS Modules (verbose), styled-components (runtime overhead), plain CSS (no system discipline)

---

## ADR-010: React Hook Form + Zod for Forms

**Date**: 2024-12  
**Status**: Accepted

**Decision**: React Hook Form for form state management, Zod for schema validation and TypeScript type inference.

**Reason**:
- Zod schemas are both runtime validators and TypeScript type sources (single source of truth)
- RHF is performant (uncontrolled inputs by default)
- Zod schemas can be shared with backend via OpenAPI spec comparison

**Rejected**: Formik (slower re-renders), Yup (no TS type inference from schema)
