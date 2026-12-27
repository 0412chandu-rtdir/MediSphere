# 05 — Database Design

## Strategy

- Database: Microsoft SQL Server 2022
- ORM: Entity Framework Core with Code-First migrations
- Multi-tenancy: `TenantId` column on every tenant-scoped table
- Soft deletes: `IsDeleted` + `DeletedAt` on clinical and patient tables
- Timestamps: `CreatedAt`, `UpdatedAt` on all tables

---

## Schema Groups

### Identity

```sql
Users
  Id            UNIQUEIDENTIFIER PK
  Email         NVARCHAR(256) UNIQUE NOT NULL
  PasswordHash  NVARCHAR(MAX) NOT NULL
  FirstName     NVARCHAR(100)
  LastName      NVARCHAR(100)
  IsActive      BIT DEFAULT 1
  CreatedAt     DATETIME2
  UpdatedAt     DATETIME2

Roles
  Id    UNIQUEIDENTIFIER PK
  Name  NVARCHAR(100) UNIQUE NOT NULL   -- SuperAdmin, OrgAdmin, Doctor, Nurse, ...
  Scope NVARCHAR(50)                    -- Platform | Organization | Patient

Permissions
  Id    UNIQUEIDENTIFIER PK
  Name  NVARCHAR(200) UNIQUE NOT NULL   -- e.g. patients:read, encounters:write

RolePermissions
  RoleId        FK → Roles.Id
  PermissionId  FK → Permissions.Id
  PK(RoleId, PermissionId)
```

### Organizations

```sql
Organizations
  Id          UNIQUEIDENTIFIER PK  -- this IS the TenantId
  Name        NVARCHAR(200) NOT NULL
  Slug        NVARCHAR(100) UNIQUE NOT NULL
  Npi         NVARCHAR(20)
  Type        NVARCHAR(50)         -- Hospital | Clinic | Laboratory
  Status      NVARCHAR(50)         -- Pending | Active | Suspended
  CreatedAt   DATETIME2

OrganizationLocations
  Id              UNIQUEIDENTIFIER PK
  OrganizationId  FK → Organizations.Id
  Name            NVARCHAR(200)
  Address         NVARCHAR(500)
  City            NVARCHAR(100)
  State           NVARCHAR(2)
  ZipCode         NVARCHAR(10)
  IsDefault       BIT

Departments
  Id              UNIQUEIDENTIFIER PK
  OrganizationId  FK → Organizations.Id  (TenantId)
  Name            NVARCHAR(200)
  Code            NVARCHAR(50)

Memberships
  Id              UNIQUEIDENTIFIER PK
  UserId          FK → Users.Id
  OrganizationId  FK → Organizations.Id
  RoleId          FK → Roles.Id
  Status          NVARCHAR(50)   -- Active | Pending | Revoked
  InvitedAt       DATETIME2
  JoinedAt        DATETIME2
  UNIQUE(UserId, OrganizationId, RoleId)
```

### Patients

```sql
Patients
  Id              UNIQUEIDENTIFIER PK
  TenantId        FK → Organizations.Id  INDEX
  UserId          FK → Users.Id NULLABLE  (linked portal account)
  Mrn             NVARCHAR(50)   -- tenant-scoped unique
  FirstName       NVARCHAR(100)
  LastName        NVARCHAR(100)
  DateOfBirth     DATE
  Gender          NVARCHAR(20)
  IsActive        BIT
  CreatedAt       DATETIME2
  UNIQUE(TenantId, Mrn)

PatientIdentifiers
  Id          UNIQUEIDENTIFIER PK
  PatientId   FK → Patients.Id
  TenantId    UNIQUEIDENTIFIER  INDEX
  Type        NVARCHAR(50)   -- SSN | DriversLicense | InsuranceId
  Value       NVARCHAR(200)

PatientContacts
  Id          UNIQUEIDENTIFIER PK
  PatientId   FK → Patients.Id
  TenantId    UNIQUEIDENTIFIER
  Type        NVARCHAR(50)   -- Home | Mobile | Emergency
  Name        NVARCHAR(200)
  Phone       NVARCHAR(30)
  Email       NVARCHAR(256)
  Relationship NVARCHAR(100)

PatientAllergies
  Id              UNIQUEIDENTIFIER PK
  PatientId       FK → Patients.Id
  TenantId        UNIQUEIDENTIFIER
  Allergen        NVARCHAR(200)
  Reaction        NVARCHAR(500)
  Severity        NVARCHAR(50)   -- Mild | Moderate | Severe
  RecordedAt      DATETIME2

PatientConsents
  Id              UNIQUEIDENTIFIER PK
  PatientId       FK → Patients.Id
  TenantId        UNIQUEIDENTIFIER
  ConsentType     NVARCHAR(100)
  Granted         BIT
  RecordedAt      DATETIME2
```

### Providers

```sql
Providers
  Id              UNIQUEIDENTIFIER PK
  TenantId        FK → Organizations.Id  INDEX
  UserId          FK → Users.Id
  Npi             NVARCHAR(20)
  LicenseNumber   NVARCHAR(100)
  LicenseState    NVARCHAR(2)
  IsActive        BIT

ProviderSpecializations
  Id            UNIQUEIDENTIFIER PK
  ProviderId    FK → Providers.Id
  Specialty     NVARCHAR(200)   -- e.g. Internal Medicine, Cardiology
  IsPrimary     BIT

ProviderSchedules
  Id            UNIQUEIDENTIFIER PK
  ProviderId    FK → Providers.Id
  TenantId      UNIQUEIDENTIFIER
  DayOfWeek     TINYINT         -- 0=Sun … 6=Sat
  StartTime     TIME
  EndTime       TIME
  SlotMinutes   INT DEFAULT 30
  IsActive      BIT
```

### Appointments

```sql
Appointments
  Id              UNIQUEIDENTIFIER PK
  TenantId        FK → Organizations.Id  INDEX
  PatientId       FK → Patients.Id
  ProviderId      FK → Providers.Id
  LocationId      FK → OrganizationLocations.Id
  DepartmentId    FK → Departments.Id NULLABLE
  ScheduledAt     DATETIME2
  DurationMinutes INT DEFAULT 30
  Status          NVARCHAR(50)   -- Scheduled|Confirmed|Arrived|InProgress|Completed|Cancelled|NoShow
  CancellationReason NVARCHAR(500) NULLABLE
  Notes           NVARCHAR(1000) NULLABLE
  CreatedAt       DATETIME2
  INDEX(TenantId, ProviderId, ScheduledAt)
  -- Concurrency: optimistic via RowVersion
  RowVersion      ROWVERSION
```

### Clinical Records

```sql
Encounters
  Id              UNIQUEIDENTIFIER PK
  TenantId        FK → Organizations.Id  INDEX
  PatientId       FK → Patients.Id
  ProviderId      FK → Providers.Id
  AppointmentId   FK → Appointments.Id NULLABLE
  ChiefComplaint  NVARCHAR(500)
  Status          NVARCHAR(50)   -- Draft | Signed | Amended
  SignedAt        DATETIME2 NULLABLE
  SignedById      FK → Users.Id NULLABLE
  CreatedAt       DATETIME2

ClinicalNotes
  Id          UNIQUEIDENTIFIER PK
  EncounterId FK → Encounters.Id
  TenantId    UNIQUEIDENTIFIER
  NoteType    NVARCHAR(100)   -- SubjectiveNote | ObjectiveNote | Assessment | Plan
  Content     NVARCHAR(MAX)
  CreatedAt   DATETIME2

VitalObservations
  Id              UNIQUEIDENTIFIER PK
  EncounterId     FK → Encounters.Id
  TenantId        UNIQUEIDENTIFIER
  ObservationType NVARCHAR(100)  -- BloodPressure | HeartRate | Temperature | Weight | Height | SpO2
  Value           NVARCHAR(50)
  Unit            NVARCHAR(20)
  RecordedAt      DATETIME2

Diagnoses
  Id              UNIQUEIDENTIFIER PK
  EncounterId     FK → Encounters.Id
  TenantId        UNIQUEIDENTIFIER
  IcdCode         NVARCHAR(20)   -- ICD-10-CM
  Description     NVARCHAR(500)
  DiagnosisType   NVARCHAR(50)   -- Primary | Secondary | Differential
  Status          NVARCHAR(50)   -- Active | Resolved

TreatmentPlans
  Id          UNIQUEIDENTIFIER PK
  EncounterId FK → Encounters.Id
  TenantId    UNIQUEIDENTIFIER
  Plan        NVARCHAR(MAX)
  CreatedAt   DATETIME2

EncounterAmendments
  Id                  UNIQUEIDENTIFIER PK
  OriginalEncounterId FK → Encounters.Id
  TenantId            UNIQUEIDENTIFIER
  AmendedById         FK → Users.Id
  Reason              NVARCHAR(500)
  AmendedAt           DATETIME2
```

### Prescriptions

```sql
Medications
  Id          UNIQUEIDENTIFIER PK
  Name        NVARCHAR(200)
  GenericName NVARCHAR(200)
  Form        NVARCHAR(100)   -- Tablet | Capsule | Liquid | Injection
  Strength    NVARCHAR(100)

Prescriptions
  Id          UNIQUEIDENTIFIER PK
  TenantId    FK → Organizations.Id  INDEX
  EncounterId FK → Encounters.Id
  PatientId   FK → Patients.Id
  ProviderId  FK → Providers.Id
  IssuedAt    DATETIME2
  Status      NVARCHAR(50)   -- Active | Expired | Cancelled

PrescriptionItems
  Id              UNIQUEIDENTIFIER PK
  PrescriptionId  FK → Prescriptions.Id
  MedicationId    FK → Medications.Id
  Dosage          NVARCHAR(100)
  Frequency       NVARCHAR(100)
  DurationDays    INT
  Refills         INT DEFAULT 0
  Instructions    NVARCHAR(500)
```

### Laboratory

```sql
LabTestCatalog
  Id          UNIQUEIDENTIFIER PK
  Code        NVARCHAR(50) UNIQUE
  Name        NVARCHAR(200)
  Category    NVARCHAR(100)
  Unit        NVARCHAR(50)
  NormalRange NVARCHAR(100)

LabOrders
  Id          UNIQUEIDENTIFIER PK
  TenantId    FK → Organizations.Id  INDEX
  PatientId   FK → Patients.Id
  ProviderId  FK → Providers.Id
  EncounterId FK → Encounters.Id NULLABLE
  OrderedAt   DATETIME2
  Status      NVARCHAR(50)   -- Ordered | Collected | Processing | Resulted | Verified

LabOrderItems
  Id          UNIQUEIDENTIFIER PK
  LabOrderId  FK → LabOrders.Id
  TestId      FK → LabTestCatalog.Id

LabResults
  Id              UNIQUEIDENTIFIER PK
  LabOrderItemId  FK → LabOrderItems.Id
  TenantId        UNIQUEIDENTIFIER
  Value           NVARCHAR(500)
  IsAbnormal      BIT
  VerifiedAt      DATETIME2 NULLABLE
  VerifiedById    FK → Users.Id NULLABLE
  ReleasedAt      DATETIME2 NULLABLE
```

### Billing

```sql
Invoices
  Id          UNIQUEIDENTIFIER PK
  TenantId    FK → Organizations.Id  INDEX
  PatientId   FK → Patients.Id
  EncounterId FK → Encounters.Id NULLABLE
  InvoiceNumber NVARCHAR(50)   -- tenant-scoped unique
  Status      NVARCHAR(50)   -- Draft | Issued | PartiallyPaid | Paid | Void
  IssuedAt    DATETIME2 NULLABLE
  DueAt       DATETIME2 NULLABLE
  TotalAmount DECIMAL(18,2)
  UNIQUE(TenantId, InvoiceNumber)

InvoiceItems
  Id          UNIQUEIDENTIFIER PK
  InvoiceId   FK → Invoices.Id
  CptCode     NVARCHAR(10)
  Description NVARCHAR(200)
  Quantity    INT
  UnitPrice   DECIMAL(18,2)
  TotalPrice  DECIMAL(18,2)

Payments
  Id          UNIQUEIDENTIFIER PK
  InvoiceId   FK → Invoices.Id
  TenantId    UNIQUEIDENTIFIER
  Amount      DECIMAL(18,2)
  Method      NVARCHAR(50)   -- Cash | Card | Insurance | Check
  PaidAt      DATETIME2
  Reference   NVARCHAR(200) NULLABLE

InsurancePolicies
  Id              UNIQUEIDENTIFIER PK
  PatientId       FK → Patients.Id
  TenantId        UNIQUEIDENTIFIER
  PayerName       NVARCHAR(200)
  PolicyNumber    NVARCHAR(100)
  GroupNumber     NVARCHAR(100)
  PrimaryInsured  NVARCHAR(200)
  EffectiveFrom   DATE
  EffectiveTo     DATE NULLABLE

Claims
  Id          UNIQUEIDENTIFIER PK
  InvoiceId   FK → Invoices.Id
  TenantId    UNIQUEIDENTIFIER
  PolicyId    FK → InsurancePolicies.Id
  Status      NVARCHAR(50)   -- Draft | Submitted | Accepted | Rejected | Paid
  SubmittedAt DATETIME2 NULLABLE
  ClaimAmount DECIMAL(18,2)
```

### Platform

```sql
SubscriptionPlans
  Id          UNIQUEIDENTIFIER PK
  Name        NVARCHAR(100)   -- Starter | Professional | Enterprise
  PriceMonth  DECIMAL(18,2)
  MaxProviders INT
  MaxPatients  INT

Subscriptions
  Id              UNIQUEIDENTIFIER PK
  OrganizationId  FK → Organizations.Id
  PlanId          FK → SubscriptionPlans.Id
  Status          NVARCHAR(50)   -- Active | Cancelled | Expired
  StartDate       DATE
  EndDate         DATE NULLABLE

Notifications
  Id          UNIQUEIDENTIFIER PK
  TenantId    UNIQUEIDENTIFIER
  UserId      FK → Users.Id
  Title       NVARCHAR(200)
  Body        NVARCHAR(1000)
  Type        NVARCHAR(100)
  IsRead      BIT DEFAULT 0
  CreatedAt   DATETIME2

AuditEvents
  Id          UNIQUEIDENTIFIER PK
  TenantId    UNIQUEIDENTIFIER
  UserId      FK → Users.Id NULLABLE
  Action      NVARCHAR(100)   -- Created | Updated | Deleted | Accessed | Signed
  EntityType  NVARCHAR(100)
  EntityId    UNIQUEIDENTIFIER
  OldValues   NVARCHAR(MAX) NULLABLE   -- JSON
  NewValues   NVARCHAR(MAX) NULLABLE   -- JSON
  IpAddress   NVARCHAR(50)
  OccurredAt  DATETIME2
  INDEX(TenantId, OccurredAt)
  INDEX(TenantId, EntityType, EntityId)
```

---

## Key Indexes

| Table | Index Columns | Purpose |
|---|---|---|
| Patients | TenantId, LastName, FirstName | Patient search |
| Patients | TenantId, DateOfBirth | Duplicate detection |
| Appointments | TenantId, ProviderId, ScheduledAt | Availability query |
| Encounters | TenantId, PatientId | Patient chart |
| AuditEvents | TenantId, OccurredAt | Audit log paging |
| LabResults | TenantId (via LabOrderItems join) | Lab result lookup |

---

## Naming Conventions

- Tables: PascalCase singular noun (`Patient`, not `Patients`)
- PK: always `Id` of type `UNIQUEIDENTIFIER` (GUID)
- FK: `{ReferencedTable}Id`
- Timestamps: `CreatedAt`, `UpdatedAt`, `DeletedAt`
- Soft delete: `IsDeleted BIT DEFAULT 0`
