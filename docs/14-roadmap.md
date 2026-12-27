# 14 — Roadmap

## Development Order
`Documentation → Architecture → Database → UI → Backend → Frontend Integration → Testing → Deployment`

---

## Phase 0 — Foundation ✅
**Goal**: Complete documentation, architecture decisions, database schema

- [x] Product overview and requirements
- [x] System architecture document
- [x] Database schema design
- [x] Multi-tenancy strategy
- [x] Security architecture
- [x] HIPAA considerations
- [x] FHIR integration plan
- [x] Testing strategy
- [x] Deployment strategy
- [x] Roadmap and ADR log
- [x] README, AGENTS.md
- [x] Project folder structure

---

## Phase 1 — Project Scaffold
**Goal**: Working monorepo, buildable backend solution, TypeScript+Tailwind frontend

Backend:
- [ ] .NET 10 solution with all module projects
- [ ] BuildingBlocks (Common, Domain, Infrastructure)
- [ ] global.json, Directory.Build.props, Directory.Packages.props
- [ ] Empty Host/MediSphere.Api with Swagger
- [ ] docker-compose.yml with SQL Server + Redis + MailHog

Frontend:
- [ ] Migrate to TypeScript
- [ ] Add Tailwind CSS
- [ ] Add React Router v6
- [ ] Add TanStack Query
- [ ] Add React Hook Form + Zod
- [ ] Design system tokens and base components
- [ ] App shell with sidebar + top nav
- [ ] 22 screen routes (stubbed)

---

## Phase 2 — Identity, Auth, Organizations
**Goal**: Full authentication flow, org onboarding, multi-tenancy working

Backend:
- [ ] Identity module (Users, Roles, Permissions)
- [ ] JWT auth with refresh tokens
- [ ] Organization module (registration, approval, locations, departments)
- [ ] Membership module (invitations, roles)
- [ ] Tenant resolution middleware
- [ ] EF Core global query filters
- [ ] Database migrations

Frontend:
- [ ] Login screen
- [ ] Register screen
- [ ] Forgot/reset password
- [ ] Organization onboarding wizard
- [ ] Organization settings screen
- [ ] User & role management screen
- [ ] Staff invitation flow

---

## Phase 3 — Patients, Providers, Appointments
**Goal**: Core clinical scheduling workflow

Backend:
- [ ] Patient module (registration, search, allergies, contacts)
- [ ] Provider module (registration, schedules, availability)
- [ ] Appointment module (booking, calendar, check-in)
- [ ] Double-booking prevention

Frontend:
- [ ] Patient list + search
- [ ] Patient registration form
- [ ] Patient profile
- [ ] Doctor management
- [ ] Doctor dashboard
- [ ] Appointment calendar
- [ ] Appointment booking form

---

## Phase 4 — EHR, Encounters, Prescriptions
**Goal**: Clinical documentation workflow

Backend:
- [ ] Clinical Records module (encounters, vitals, diagnoses, notes)
- [ ] Encounter signing and amendment logic
- [ ] Prescriptions module

Frontend:
- [ ] Clinical encounter screen
- [ ] EHR patient chart
- [ ] Prescription management

---

## Phase 5 — Patient Portal
**Goal**: Patients can access their own data

Backend:
- [ ] Patient-scoped authorization
- [ ] Portal endpoints (appointments, records, prescriptions, results, invoices)

Frontend:
- [ ] Patient portal layout
- [ ] Portal: appointments view
- [ ] Portal: medical records
- [ ] Portal: prescriptions
- [ ] Portal: lab results
- [ ] Portal: invoices

---

## Phase 6 — Laboratory, Billing
**Goal**: Complete clinical and financial cycle

Backend:
- [ ] Laboratory module (orders, samples, results, verification)
- [ ] Billing module (invoices, payments, claims)

Frontend:
- [ ] Laboratory management screen
- [ ] Billing screen

---

## Phase 7 — Notifications, FHIR
**Goal**: Notifications working, FHIR R4 export

Backend:
- [ ] Notifications module (in-app + email)
- [ ] FHIR R4 adapter layer
- [ ] FHIR endpoints for key resources

Frontend:
- [ ] Notification bell + panel

---

## Phase 8 — Testing, Docker, CI/CD
**Goal**: Full test coverage, production-ready deployment

- [ ] Architecture tests (NetArchTest)
- [ ] Integration tests (Testcontainers)
- [ ] Playwright E2E tests for first end-to-end workflow
- [ ] GitHub Actions CI pipeline
- [ ] Production Docker images
- [ ] Azure deployment preparation

---

## First End-to-End Workflow (target: Phase 3)
1. SaaS Admin activates an organization
2. OrgAdmin invited and onboards the clinic
3. OrgAdmin invites Doctor + Receptionist
4. Receptionist registers a patient
5. Receptionist books appointment
6. Doctor opens patient chart
7. Doctor creates encounter (vitals, diagnosis, notes)
8. Doctor creates prescription
9. Doctor signs encounter
10. Patient views record in portal

This workflow must pass an E2E Playwright test before Phase 4 begins.
