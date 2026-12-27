# Demo Credentials

All demo accounts use password: `Demo@123!`

> **Never show these in the UI.** This file is the only place they appear.

## Staff Accounts

| Role | Email | Password | Notes |
|---|---|---|---|
| Super Admin | `admin@medisphere.demo` | `Demo@123!` | Platform-level access |
| Org Admin | `orgadmin@medisphere.demo` | `Demo@123!` | Riverside Medical Center |
| Doctor | `doctor@medisphere.demo` | `Demo@123!` | Dr. Michael Chen |
| Receptionist | `receptionist@medisphere.demo` | `Demo@123!` | Sarah Kim |

## Patient Portal Account

| Role | Email | Password | Notes |
|---|---|---|---|
| Patient | `patient@medisphere.demo` | `Demo@123!` | Emily Johnson — access `/api/v1/portal/*` |

## Login Flow

```json
POST /api/v1/auth/login
{
  "email": "doctor@medisphere.demo",
  "password": "Demo@123!",
  "organizationId": "<org-id-from-seed-log>"
}
```

The response includes `accessToken` — use it as `Bearer <token>` on all subsequent requests.

The patient portal login is the same endpoint with `patient@medisphere.demo`.

## Demo Organization

- **Name**: Riverside Medical Center
- **Type**: Hospital
- **NPI**: 1234567890
- **Location**: 1247 Riverside Drive, Springfield, IL 62701
