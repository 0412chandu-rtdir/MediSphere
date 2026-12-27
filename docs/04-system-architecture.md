# 04 — System Architecture

## Architecture Style

**Modular Monolith + Clean Architecture**

A single deployable unit with well-defined internal module boundaries. Modules communicate through in-process C# interfaces — no HTTP calls between modules. This gives us the simplicity of a monolith with the boundary discipline of microservices, without the operational complexity.

## Why Not Microservices

- Learning project: operational complexity of k8s, service mesh, distributed tracing would obscure the domain learning
- Shared database with tenant isolation is simpler to reason about at this scale
- Module boundaries are enforced by the compiler and architecture tests — can extract to services later if needed

## Layer Structure (per module)

```
Domain Layer
  └── Entities, Value Objects, Domain Events, Aggregates, Domain Interfaces

Application Layer
  └── Commands, Queries, Handlers (MediatR), DTOs, Validators, Service Interfaces

Infrastructure Layer
  └── EF Core DbContext, Repositories, External Services, Email, Storage

API Layer
  └── Controllers, Request/Response models, Middleware, DI registration
```

**Dependency rule:** Domain ← Application ← Infrastructure ← API (arrows = "depends on")

## Module Map

```
MediSphere.sln
│
├── BuildingBlocks/
│   ├── MediSphere.Common          ← Result<T>, PagedList, Guard, extensions
│   ├── MediSphere.Domain          ← Entity<T>, AggregateRoot, DomainEvent, ValueObject
│   └── MediSphere.Infrastructure  ← DbContext base, audit interceptor, outbox
│
├── Host/
│   └── MediSphere.Api             ← Program.cs, middleware, DI wiring, Swagger
│
└── Modules/
    ├── Identity/                  ← Users, Auth, Roles, Permissions
    ├── Organizations/             ← Orgs, Locations, Departments, Memberships
    ├── Patients/                  ← Patient records, allergies, contacts
    ├── Providers/                 ← Doctors, credentials, schedules
    ├── Appointments/              ← Booking, calendar, check-in
    ├── ClinicalRecords/           ← Encounters, vitals, diagnoses, notes
    ├── Prescriptions/             ← Medication orders
    ├── Laboratory/                ← Orders, samples, results
    ├── Billing/                   ← Invoices, payments, claims
    ├── Notifications/             ← In-app + email notifications
    └── Audit/                     ← Audit event log (append-only)
```

## Cross-Cutting Concerns

| Concern | Implementation |
|---|---|
| Multi-tenancy | `ITenantEntity` + EF Core global query filters |
| Current user | `ICurrentUserService` resolved from JWT claims |
| Audit logging | EF Core SaveChanges interceptor → Audit module |
| Validation | FluentValidation pipeline behavior (MediatR) |
| Error handling | `Result<T>` pattern + global exception middleware |
| Logging | Serilog → console (dev) + Application Insights (prod) |
| Caching | Redis (distributed), IMemoryCache (in-process) |
| Background jobs | Outbox pattern → hosted service worker |

## Request Flow

```
HTTP Request
  → Authentication Middleware (JWT validation)
  → Tenant Resolution Middleware (org membership lookup)
  → Controller (parse, map to Command/Query)
  → MediatR Pipeline
      → Logging Behavior
      → Validation Behavior (FluentValidation)
      → Authorization Behavior
      → Handler (business logic)
  → Response mapping (DTO → HTTP response)
```

## Infrastructure Diagram (Dev)

```
Browser / Mobile
      │
      ▼
  React Frontend (Vite dev server :5173)
      │  REST + JSON
      ▼
  ASP.NET Core API (:5000)
      │
      ├──▶ SQL Server 2022 (Docker :1433)
      ├──▶ Redis (Docker :6379)
      └──▶ SMTP (MailHog Docker :1025 / :8025)
```

## ADR Summary

See [15-development-decisions.md](15-development-decisions.md) for full records.

| Decision | Choice | Reason |
|---|---|---|
| Architecture | Modular Monolith | Simpler ops, same boundary discipline |
| Auth | ASP.NET Identity + JWT | Industry standard, MFA-ready |
| ORM | EF Core | Native to .NET, migration support |
| Multi-tenancy | Shared DB + TenantId filter | Simple to start, upgrade path exists |
| Frontend state | TanStack Query | Best-in-class server state, cache |
| Validation | Zod (FE) + FluentValidation (BE) | Both declarative and type-safe |
