# 11 — FHIR Integration

## Overview

HL7 FHIR R4 (Fast Healthcare Interoperability Resources) is the modern standard for healthcare data exchange. MediSphere will implement a FHIR R4 export layer in Phase 7.

## Why FHIR

- Required for CMS interoperability rules (21st Century Cures Act)
- Standard for exchanging data with insurers, labs, referral networks
- Enables patient data portability
- Required for EHR certification

## Architecture

A dedicated FHIR adapter layer translates MediSphere's internal domain models to FHIR resources. It does **not** replace the internal domain model — the internal model is optimized for the application; FHIR is the exchange format.

```
MediSphere Domain Model
        │
        ▼
  FHIR Adapter Layer         (backend/Modules/Fhir/)
        │
        ▼
  FHIR R4 JSON Resources     (exposed at /fhir/r4/)
```

## FHIR Resource Mapping

| MediSphere Entity | FHIR R4 Resource |
|---|---|
| Patient | Patient |
| Provider (Doctor) | Practitioner |
| Organization | Organization |
| Department | OrganizationAffiliation |
| Appointment | Appointment |
| Encounter | Encounter |
| VitalObservation | Observation |
| Diagnosis | Condition |
| Prescription | MedicationRequest |
| PrescriptionItem | MedicationRequest.dosageInstruction |
| LabOrder | ServiceRequest |
| LabResult | DiagnosticReport + Observation |
| PatientAllergy | AllergyIntolerance |

## Planned FHIR Endpoints (Phase 7)

```
GET  /fhir/r4/Patient/{id}
GET  /fhir/r4/Patient?identifier={mrn}
GET  /fhir/r4/Encounter?patient={id}
GET  /fhir/r4/Observation?patient={id}&category=vital-signs
GET  /fhir/r4/Condition?patient={id}
GET  /fhir/r4/MedicationRequest?patient={id}
GET  /fhir/r4/DiagnosticReport?patient={id}
GET  /fhir/r4/AllergyIntolerance?patient={id}
```

Bulk export (FHIR Bulk Data IG) for payer connections:
```
POST /fhir/r4/$export
GET  /fhir/r4/$export-status/{jobId}
```

## Terminology

| Standard | Use |
|---|---|
| ICD-10-CM | Diagnosis codes (`Condition.code`) |
| CPT | Procedure/billing codes (`Claim.item.productOrService`) |
| LOINC | Lab test codes (`Observation.code`) |
| SNOMED CT | Clinical findings (future) |
| RxNorm | Medication codes (`MedicationRequest.medicationCodeableConcept`) |
| NPI | Provider identifier (`Practitioner.identifier`) |

## Implementation Plan (Phase 7)

1. Add Firely SDK (Hl7.Fhir.R4 NuGet package) to FHIR module
2. Create mapper classes for each resource type
3. Implement FHIR search parameters on key resources
4. Add FHIR capability statement endpoint (`/fhir/r4/metadata`)
5. Write integration tests verifying FHIR resource validity
6. Document conformance profile
