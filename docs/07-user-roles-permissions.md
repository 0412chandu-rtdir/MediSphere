# 07 — User Roles & Permissions

## Role Scopes

| Scope | Description |
|---|---|
| Platform | Applies globally, not tied to any organization |
| Organization | Applies within one organization |
| Patient | Applies to the patient's own data only |

---

## Roles

| Role | Scope | Description |
|---|---|---|
| SuperAdmin | Platform | Full platform access, org management |
| OrgAdmin | Organization | Manage org settings, staff, memberships |
| Doctor | Organization | Clinical encounters, prescriptions, lab orders |
| Nurse | Organization | Vitals, pre-visit notes, medication review |
| Receptionist | Organization | Patient registration, appointment booking |
| BillingStaff | Organization | Invoices, payments, insurance claims |
| LabTechnician | Organization | Sample collection, result entry and verification |
| Pharmacist | Organization | View and acknowledge prescriptions |
| Patient | Patient | Own appointments, records, bills |

---

## Permissions Matrix

### Patient Module

| Permission | SuperAdmin | OrgAdmin | Doctor | Nurse | Receptionist | Billing | Lab | Pharma | Patient |
|---|---|---|---|---|---|---|---|---|---|
| patients:read | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | own |
| patients:write | ✅ | ✅ | — | — | ✅ | — | — | — | — |
| patients:delete | ✅ | ✅ | — | — | — | — | — | — | — |

### Appointments

| Permission | Doctor | Nurse | Receptionist | Patient |
|---|---|---|---|---|
| appointments:read | ✅ | ✅ | ✅ | own |
| appointments:write | ✅ | — | ✅ | request |
| appointments:cancel | ✅ | — | ✅ | own |

### Clinical Records

| Permission | Doctor | Nurse | Receptionist | Patient |
|---|---|---|---|---|
| encounters:read | ✅ | ✅ | — | released only |
| encounters:write | ✅ | — | — | — |
| encounters:sign | ✅ | — | — | — |
| vitals:write | ✅ | ✅ | — | — |
| diagnoses:write | ✅ | — | — | — |

### Prescriptions

| Permission | Doctor | Nurse | Pharmacist | Patient |
|---|---|---|---|---|
| prescriptions:read | ✅ | ✅ | ✅ | own |
| prescriptions:write | ✅ | — | — | — |

### Lab

| Permission | Doctor | LabTechnician | Patient |
|---|---|---|---|
| laborders:write | ✅ | — | — |
| labresults:write | — | ✅ | — |
| labresults:verify | — | ✅ | — |
| labresults:read | ✅ | ✅ | released |

### Billing

| Permission | BillingStaff | OrgAdmin | Patient |
|---|---|---|---|
| invoices:read | ✅ | ✅ | own |
| invoices:write | ✅ | ✅ | — |
| claims:write | ✅ | — | — |
| payments:write | ✅ | — | — |

---

## Implementation

Permissions are stored in the database (`Permissions` table) and assigned to roles via `RolePermissions`.

The authorization pipeline checks:

```csharp
// 1. User is authenticated (JWT valid)
// 2. User has an active membership in the target organization
// 3. User's role has the required permission

[HasPermission("encounters:write")]
public async Task<IActionResult> CreateEncounter(...)
```

**Never rely on role names alone in business logic.** Always check the specific permission string.

---

## Multiple Roles

A user can hold multiple roles in the same organization (e.g., Doctor + OrgAdmin). Their effective permissions are the union of all role permissions.

A user can also be a member of multiple organizations with different roles in each.
