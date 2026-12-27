# 08 — API Design

## Base URL

```
Development: https://localhost:5001/api
Production:  https://api.medisphere.app/api
```

## Versioning

URL-based versioning: `/api/v1/...`

Default version is v1. Breaking changes increment the version.

## Authentication

All endpoints (except auth and health) require:
```
Authorization: Bearer <jwt_token>
```

## Response Format

### Success
```json
{
  "data": { ... },
  "meta": {
    "page": 1,
    "pageSize": 20,
    "total": 150
  }
}
```

### Error
```json
{
  "type": "https://medisphere.app/errors/validation",
  "title": "Validation Failed",
  "status": 400,
  "errors": {
    "email": ["Email is required"],
    "dateOfBirth": ["Must be in the past"]
  },
  "traceId": "00-abc123-def456-00"
}
```

## Pagination

All list endpoints support:
```
GET /api/v1/patients?page=1&pageSize=20&sortBy=lastName&sortDir=asc&search=smith
```

## Key Endpoints

### Auth
```
POST /api/v1/auth/register
POST /api/v1/auth/login          { email, password, organizationId }
POST /api/v1/auth/refresh        { refreshToken }
POST /api/v1/auth/logout
POST /api/v1/auth/forgot-password
POST /api/v1/auth/reset-password
```

### Organizations
```
POST   /api/v1/organizations                    (register)
GET    /api/v1/organizations/{id}
PATCH  /api/v1/organizations/{id}
POST   /api/v1/organizations/{id}/approve       (SuperAdmin)
POST   /api/v1/organizations/{id}/invite-staff
GET    /api/v1/organizations/{id}/members
DELETE /api/v1/organizations/{id}/members/{userId}
```

### Patients
```
GET    /api/v1/patients                         (search + list)
POST   /api/v1/patients
GET    /api/v1/patients/{id}
PATCH  /api/v1/patients/{id}
GET    /api/v1/patients/{id}/allergies
POST   /api/v1/patients/{id}/allergies
GET    /api/v1/patients/{id}/contacts
POST   /api/v1/patients/{id}/contacts
```

### Appointments
```
GET    /api/v1/appointments                     (list by date range, provider, patient)
POST   /api/v1/appointments
GET    /api/v1/appointments/{id}
PATCH  /api/v1/appointments/{id}
POST   /api/v1/appointments/{id}/cancel
POST   /api/v1/appointments/{id}/check-in
GET    /api/v1/providers/{id}/availability      (available slots)
```

### Encounters (EHR)
```
GET    /api/v1/encounters                       (by patient or provider)
POST   /api/v1/encounters
GET    /api/v1/encounters/{id}
PATCH  /api/v1/encounters/{id}
POST   /api/v1/encounters/{id}/sign
POST   /api/v1/encounters/{id}/amend
POST   /api/v1/encounters/{id}/vitals
POST   /api/v1/encounters/{id}/diagnoses
POST   /api/v1/encounters/{id}/notes
```

### Prescriptions
```
GET    /api/v1/prescriptions                    (by patient or encounter)
POST   /api/v1/prescriptions
GET    /api/v1/prescriptions/{id}
POST   /api/v1/prescriptions/{id}/cancel
```

### Lab
```
POST   /api/v1/lab-orders
GET    /api/v1/lab-orders/{id}
POST   /api/v1/lab-orders/{id}/collect-sample
POST   /api/v1/lab-orders/{id}/results
POST   /api/v1/lab-orders/{id}/verify
```

### Billing
```
GET    /api/v1/invoices
POST   /api/v1/invoices
GET    /api/v1/invoices/{id}
POST   /api/v1/invoices/{id}/issue
POST   /api/v1/invoices/{id}/payments
POST   /api/v1/invoices/{id}/claims
```

### Notifications
```
GET    /api/v1/notifications              (for current user)
PATCH  /api/v1/notifications/{id}/read
POST   /api/v1/notifications/read-all
```

## HTTP Status Codes

| Code | Usage |
|---|---|
| 200 | Success (GET, PATCH) |
| 201 | Created (POST) |
| 204 | No content (DELETE) |
| 400 | Validation error |
| 401 | Unauthenticated |
| 403 | Forbidden (authenticated but no permission) |
| 404 | Not found (or exists in another tenant — both return 404) |
| 409 | Conflict (double-booking, duplicate patient) |
| 422 | Business rule violation (e.g., signing an already-signed encounter) |
| 429 | Rate limited |
| 500 | Internal server error |

## Idempotency

POST requests that could be duplicated (e.g., payment submission) accept an `Idempotency-Key` header. Duplicate requests within 24 hours return the original response.
