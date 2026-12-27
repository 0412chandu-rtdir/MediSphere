# 02 — Product Requirements

## A. SaaS Administration

- PR-001: Super Admin can view all registered organizations
- PR-002: Super Admin can approve or reject an organization registration
- PR-003: Super Admin can suspend or reactivate an organization
- PR-004: Super Admin can view platform-level audit logs
- PR-005: Super Admin can manage subscription plans
- PR-006: Platform dashboard shows active orgs, total patients, monthly appointments

## B. Organization Management

- PR-010: Org Admin registers their organization (name, NPI, address, type)
- PR-011: Org Admin invites staff by email
- PR-012: Invited staff accepts and completes registration
- PR-013: Org Admin assigns roles to members
- PR-014: Org Admin manages departments and locations
- PR-015: Org Admin can deactivate a staff member

## C. Patient Management

- PR-020: Receptionist registers a new patient (demographics, contacts, identifiers)
- PR-021: System detects potential duplicate patients (same name + DOB + SSN last 4)
- PR-022: Patient search by name, DOB, MRN
- PR-023: Patient profile shows full history: allergies, contacts, identifiers
- PR-024: Patient can be linked to multiple organizations

## D. Provider Management

- PR-030: Org Admin registers a provider (doctor, nurse)
- PR-031: Provider has specializations and credentials
- PR-032: Provider is assigned to departments
- PR-033: Provider sets their weekly availability schedule

## E. Appointment Management

- PR-040: Receptionist books an appointment for a patient with a provider
- PR-041: System prevents double-booking at the server level
- PR-042: Appointment can be rescheduled or cancelled with reason
- PR-043: Calendar view shows provider's daily/weekly schedule
- PR-044: Patient checks in; appointment status changes to Arrived
- PR-045: Appointment status flow: Scheduled → Confirmed → Arrived → InProgress → Completed | Cancelled | NoShow

## F. Clinical Records (EHR)

- PR-050: Doctor opens a patient chart showing full history
- PR-051: Doctor creates an encounter linked to an appointment
- PR-052: Doctor records: chief complaint, vitals, clinical notes, diagnoses, treatment plan
- PR-053: Doctor signs the encounter (locked after signing)
- PR-054: Signed encounter can only be amended — never overwritten
- PR-055: Amendment creates a new linked record with the original preserved
- PR-056: Diagnoses use ICD-10-CM codes

## G. Prescription Management

- PR-060: Doctor creates a medication order within an encounter
- PR-061: Prescription includes: medication, dosage, frequency, duration, refills
- PR-062: Prescription history is visible in patient chart
- PR-063: Pharmacist can view and acknowledge prescriptions

## H. Laboratory Management

- PR-070: Doctor orders lab tests for a patient
- PR-071: Lab Technician records sample collection
- PR-072: Lab Technician enters test results
- PR-073: Results are verified before release to patient chart
- PR-074: Patient can view released results in portal

## I. Billing

- PR-080: Encounter completion triggers an invoice draft
- PR-081: Billing staff reviews and finalizes the invoice
- PR-082: Invoice items include CPT codes and charges
- PR-083: Patient's insurance information is stored
- PR-084: Billing staff submits a claim
- PR-085: Payment is recorded against an invoice

## J. Patient Portal

- PR-090: Patient logs in and sees their upcoming appointments
- PR-091: Patient can request a new appointment
- PR-092: Patient views permitted clinical records (released encounters)
- PR-093: Patient views active prescriptions
- PR-094: Patient views released lab results
- PR-095: Patient views their invoices and payment history
- PR-096: Patient manages consent preferences

## K. Notifications

- PR-100: System sends appointment reminders (email/in-app)
- PR-101: System sends invitation emails to new staff
- PR-102: System notifies doctor when lab results are ready
- PR-103: In-app notification bell with unread count
