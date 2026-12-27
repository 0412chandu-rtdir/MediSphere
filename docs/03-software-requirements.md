# 03 — Software Requirements

## Non-Functional Requirements

### Performance
- SR-P01: API p95 response time < 300 ms for list endpoints under normal load
- SR-P02: Appointment availability query < 100 ms with proper indexing
- SR-P03: Patient search returns in < 200 ms for up to 1 million patients per tenant

### Security
- SR-S01: All API endpoints require authentication except /health, /auth/login, /auth/register
- SR-S02: JWT tokens expire in 60 minutes; refresh tokens expire in 7 days
- SR-S03: Passwords hashed with bcrypt (cost factor 12)
- SR-S04: All data in transit over HTTPS/TLS 1.2+
- SR-S05: SQL Server transparent data encryption for data at rest
- SR-S06: Rate limiting: 100 req/min per IP on auth endpoints, 1000 req/min per tenant elsewhere
- SR-S07: Audit log every write operation (who, what, when, tenant)

### Multi-Tenancy
- SR-T01: Every tenant-scoped table has a TenantId column
- SR-T02: EF Core global query filters enforce TenantId on every query
- SR-T03: Architecture tests fail if any tenant entity is queried without the filter
- SR-T04: TenantId is never accepted from the request body for sensitive operations

### Availability
- SR-A01: Target 99.5% uptime (learning project; not SLA-bound)
- SR-A02: Health check endpoint at /health returns service status and DB connectivity

### Maintainability
- SR-M01: All modules independent — no direct project references between unrelated modules
- SR-M02: Architecture tests (ArchUnitNET / NetArchTest) enforce layer rules
- SR-M03: No compiler warnings in production builds
- SR-M04: All public APIs documented with XML comments and Swagger

### Scalability
- SR-SC01: Stateless API — horizontal scaling possible
- SR-SC02: Redis for distributed session cache and rate limiting
- SR-SC03: Background jobs via outbox pattern (no direct calls to external services in handlers)

### Compliance Readiness
- SR-C01: Audit trail for every PHI access and modification
- SR-C02: Signed encounters immutable — amendment creates new record
- SR-C03: Soft delete for patient data (no hard deletes of clinical records)
- SR-C04: FHIR R4 export endpoint for major resources (Phase 7)

## Constraints

- .NET 10 SDK (pinned in global.json)
- SQL Server 2022 (Docker image: mcr.microsoft.com/mssql/server:2022-latest)
- Node.js 20+
- No real patient data in any environment
- No real payment gateway in Phase 1–6
