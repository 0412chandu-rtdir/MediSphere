# 10 — HIPAA Considerations

## Disclaimer

MediSphere is a **learning project**. It is designed with HIPAA readiness in mind but is **not HIPAA certified**. This document describes what is implemented, what is planned, and what operational steps a real deployment would need.

---

## What "HIPAA Compliant" Actually Requires

HIPAA compliance is not just a software checklist. It requires:

1. **Administrative safeguards** — policies, training, incident response procedures
2. **Physical safeguards** — data center security, workstation controls
3. **Technical safeguards** — access controls, audit logging, encryption (implemented here)
4. **Business Associate Agreements (BAAs)** — signed agreements with every vendor that handles PHI (AWS, email provider, etc.)
5. **Risk assessment** — documented analysis of risks to ePHI
6. **Breach notification procedures** — documented response within 60 days

A web application alone cannot be HIPAA compliant. The organization running it must meet all of the above.

---

## Technical Safeguards — Implementation Status

| Requirement | Status | Notes |
|---|---|---|
| Unique user identification | ✅ Planned | UUID per user, no shared accounts |
| Automatic logoff | ✅ Planned | 60-min JWT expiry, session timeout |
| Audit controls | ✅ Planned | AuditEvents table, every write logged |
| Integrity controls | ✅ Planned | Signed encounters are immutable |
| Transmission security | ✅ Planned | HTTPS/TLS 1.2+ enforced |
| Encryption at rest | ✅ Planned | SQL Server TDE |
| Access control | ✅ Planned | RBAC + permission checks |
| Emergency access | ⏳ Future | Break-glass procedure for SuperAdmin |
| Audit log review | ⏳ Future | Admin UI for reviewing audit logs |
| PHI column encryption | ⏳ Future | Column-level encryption for SSN, DOB |

---

## Data Minimization

- Only collect PHI necessary for the clinical workflow
- Do not log PHI in application logs
- Soft-delete patient records (legal hold requirement)
- Patient portal shows only released/permitted records

---

## Synthetic Data Only

All seed data, test data, and demo data must be synthetic.

Use tools like Bogus (C#) or Faker.js (TypeScript) to generate realistic but fake patient data. Never use real names, SSNs, or medical record numbers.

---

## Operational Steps for Production Readiness

If this were deployed as a real product, the following would be required:

1. Sign a BAA with the cloud provider (AWS/Azure HIPAA eligible services)
2. Enable encryption at rest on all storage services
3. Conduct a formal risk assessment (documented)
4. Train all staff with PHI access
5. Create written policies: access control, audit review, breach response
6. Enable CloudTrail / Azure Monitor audit logs at infrastructure level
7. Penetration test the application
8. Engage a HIPAA compliance consultant

---

## HITECH Act

The HITECH Act strengthens HIPAA enforcement and adds breach notification requirements. Key additions:

- Breach notification to patients within 60 days
- Notification to HHS for breaches > 500 patients
- Business associates are directly liable (not just covered entities)

These are operational procedures, not just code requirements.
