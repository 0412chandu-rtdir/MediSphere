# MediSphere

**Enterprise Healthcare SaaS Platform**

MediSphere is a multi-tenant healthcare management platform targeting hospitals and private clinics in the United States. It manages patients, providers, appointments, EHR, prescriptions, lab orders, billing, and patient portals — all with strict tenant-level data isolation.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | React 19, TypeScript, Vite, Tailwind CSS, TanStack Query, React Router, Zod |
| Backend | C#, ASP.NET Core (.NET 10), EF Core, Clean Architecture, Modular Monolith |
| Database | Microsoft SQL Server 2022 |
| Auth | ASP.NET Core Identity + JWT Bearer |
| Infrastructure | Docker, Docker Compose, GitHub Actions, Redis, OpenTelemetry |
| Testing | xUnit, Testcontainers, Vitest, Playwright |

---

## Quick Start

### Prerequisites
- Docker Desktop
- .NET 10 SDK
- Node.js 20+

### Run the stack
```bash
docker-compose up -d
cd backend && dotnet run --project Host/MediSphere.Api
cd frontend && npm install && npm run dev
```

### Demo credentials
See [docs/demo-credentials.md](docs/demo-credentials.md) after seeding.

---

## Project Structure

```
MediSphere/
├── docs/                   # Architecture and product documentation
├── design/                 # UI mockups and diagrams
├── frontend/               # React + TypeScript + Vite
├── backend/                # .NET 10 Modular Monolith
├── infrastructure/         # Docker, CI/CD configs
├── tests/                  # Architecture + integration + e2e tests
└── docker-compose.yml
```

---

## Documentation

| Doc | Description |
|---|---|
| [01 Product Overview](docs/01-product-overview.md) | Vision, users, value proposition |
| [02 Product Requirements](docs/02-product-requirements.md) | Feature requirements by module |
| [03 Software Requirements](docs/03-software-requirements.md) | Non-functional requirements |
| [04 System Architecture](docs/04-system-architecture.md) | Architecture decisions, diagrams |
| [05 Database Design](docs/05-database-design.md) | ER diagram, tables, indexes |
| [06 Multi-Tenancy](docs/06-multi-tenancy.md) | Tenant isolation strategy |
| [07 Roles & Permissions](docs/07-user-roles-permissions.md) | RBAC model |
| [08 API Design](docs/08-api-design.md) | REST conventions, versioning |
| [09 Security Architecture](docs/09-security-architecture.md) | Auth, encryption, audit |
| [10 HIPAA Considerations](docs/10-hipaa-considerations.md) | Compliance readiness |
| [11 FHIR Integration](docs/11-fhir-integration.md) | HL7 FHIR mapping plan |
| [12 Testing Strategy](docs/12-testing-strategy.md) | Test pyramid |
| [13 Deployment Strategy](docs/13-deployment-strategy.md) | Docker, Azure, CI/CD |
| [14 Roadmap](docs/14-roadmap.md) | Phase plan |
| [15 Development Decisions](docs/15-development-decisions.md) | ADR log |

---

## Development Phases

| Phase | Scope | Status |
|---|---|---|
| 0 | Documentation, Architecture, DB Design | ✅ Done |
| 1 | Monorepo scaffold, TS+Tailwind frontend, .NET solution | ✅ Done |
| 2 | Identity, Auth, Organizations, Multi-tenancy | ✅ Done |
| 3 | Patients, Providers, Appointments | ✅ Done |
| 4 | Encounters, EHR, Prescriptions | ✅ Done |
| 5 | Patient Portal | ✅ Done |
| 6 | Laboratory, Billing | ✅ Done |
| 7 | FHIR, Notifications, Integrations | ✅ Done |
| 8 | Tests, Docker, CI/CD | ⏳ Pending |

---

## License

Learning / educational project. Not for production use. All patient data is synthetic.
