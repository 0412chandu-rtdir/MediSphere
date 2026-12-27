using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MediSphere.Identity.Infrastructure.Entities;
using MediSphere.Identity.Infrastructure.Persistence;
using MediSphere.Organizations.Domain.Entities;
using MediSphere.Organizations.Domain.Enums;
using MediSphere.Organizations.Infrastructure.Persistence;
using MediSphere.Laboratory.Domain.Entities;
using MediSphere.Laboratory.Domain.Enums;
using MediSphere.Laboratory.Infrastructure.Data;
using MediSphere.Notifications.Domain.Entities;
using MediSphere.Notifications.Domain.Enums;
using MediSphere.Notifications.Infrastructure.Data;

namespace MediSphere.Api;

/// <summary>
/// Seeds demo data for local development.
/// Only runs when the DB is empty. Never runs in production.
/// All credentials are in README.md — not shown in UI.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var identityDb = sp.GetRequiredService<IdentityDbContext>();
        var orgDb      = sp.GetRequiredService<OrganizationDbContext>();
        var userMgr    = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var roleMgr    = sp.GetRequiredService<RoleManager<ApplicationRole>>();
        var logger     = sp.GetRequiredService<ILogger<Program>>();

        // Skip if already seeded
        if (await identityDb.Users.AnyAsync()) return;

        logger.LogInformation("Seeding development data…");

        // ── 0. Seed all roles ─────────────────────────────────────────────────
        var allRoles = new[]
        {
            (ApplicationRole.Names.SuperAdmin,    MediSphere.Identity.Domain.Enums.RoleScope.Platform),
            (ApplicationRole.Names.OrgAdmin,      MediSphere.Identity.Domain.Enums.RoleScope.Organization),
            (ApplicationRole.Names.Doctor,        MediSphere.Identity.Domain.Enums.RoleScope.Organization),
            (ApplicationRole.Names.Nurse,         MediSphere.Identity.Domain.Enums.RoleScope.Organization),
            (ApplicationRole.Names.Receptionist,  MediSphere.Identity.Domain.Enums.RoleScope.Organization),
            (ApplicationRole.Names.BillingStaff,  MediSphere.Identity.Domain.Enums.RoleScope.Organization),
            (ApplicationRole.Names.LabTechnician, MediSphere.Identity.Domain.Enums.RoleScope.Organization),
            (ApplicationRole.Names.Pharmacist,    MediSphere.Identity.Domain.Enums.RoleScope.Organization),
            (ApplicationRole.Names.Patient,       MediSphere.Identity.Domain.Enums.RoleScope.Organization),
        };
        foreach (var (roleName, roleScope) in allRoles)
        {
            if (!await roleMgr.RoleExistsAsync(roleName))
                await roleMgr.CreateAsync(new ApplicationRole(roleName, roleScope));
        }

        // ── 1. Seed the demo organization ────────────────────────────────────
        var org = Organization.Create(
            "Riverside Medical Center",
            "riverside-medical",
            OrganizationType.Hospital,
            npi: "1234567890");
        org.Approve();
        orgDb.Organizations.Add(org);

        var location = OrganizationLocation.Create(
            org.Id, "Main Campus",
            "1247 Riverside Drive", "Springfield", "IL", "62701", isDefault: true);
        orgDb.Locations.Add(location);

        var dept = Department.Create(org.Id, "Internal Medicine", "INT-MED");
        orgDb.Departments.Add(dept);

        await orgDb.SaveChangesAsync();

        // ── 2. Create SuperAdmin ──────────────────────────────────────────────
        var superAdmin = ApplicationUser.Create("admin@medisphere.demo", "Platform", "Admin");
        await userMgr.CreateAsync(superAdmin, "Demo@123!");
        await userMgr.AddToRoleAsync(superAdmin, ApplicationRole.Names.SuperAdmin);

        // ── 3. Create OrgAdmin ────────────────────────────────────────────────
        var orgAdmin = ApplicationUser.Create("orgadmin@medisphere.demo", "Alex", "Rivera");
        await userMgr.CreateAsync(orgAdmin, "Demo@123!");

        identityDb.Memberships.Add(Membership.CreateActive(
            orgAdmin.Id, org.Id, ApplicationRole.Names.OrgAdmin));

        // ── 4. Create Doctor ──────────────────────────────────────────────────
        var doctor = ApplicationUser.Create("doctor@medisphere.demo", "Michael", "Chen");
        await userMgr.CreateAsync(doctor, "Demo@123!");

        identityDb.Memberships.Add(Membership.CreateActive(
            doctor.Id, org.Id, ApplicationRole.Names.Doctor));

        // ── 5. Create Receptionist ────────────────────────────────────────────
        var receptionist = ApplicationUser.Create("receptionist@medisphere.demo", "Sarah", "Kim");
        await userMgr.CreateAsync(receptionist, "Demo@123!");

        identityDb.Memberships.Add(Membership.CreateActive(
            receptionist.Id, org.Id, ApplicationRole.Names.Receptionist));

        // ── 6. Create demo Patient ────────────────────────────────────────────
        var patientUser = ApplicationUser.Create("patient@medisphere.demo", "Emily", "Johnson");
        await userMgr.CreateAsync(patientUser, "Demo@123!");
        await userMgr.AddToRoleAsync(patientUser, ApplicationRole.Names.Patient);

        identityDb.Memberships.Add(Membership.CreateActive(
            patientUser.Id, org.Id, ApplicationRole.Names.Patient));

        await identityDb.SaveChangesAsync();

        // ── 7. Seed lab test catalog ──────────────────────────────────────────
        var labDb = sp.GetRequiredService<LaboratoryDbContext>();
        if (!await labDb.LabTestCatalog.AnyAsync())
        {
            var tests = new[]
            {
                LabTestCatalog.Create("CBC",    "Complete Blood Count",        SampleType.Blood, 45m,  unit: "various"),
                LabTestCatalog.Create("BMP",    "Basic Metabolic Panel",       SampleType.Blood, 55m,  unit: "various"),
                LabTestCatalog.Create("CMP",    "Comprehensive Metabolic Panel",SampleType.Blood,65m,  unit: "various"),
                LabTestCatalog.Create("HBA1C",  "Hemoglobin A1c",              SampleType.Blood, 35m,  unit: "%",      refMin: 4.0m, refMax: 5.6m),
                LabTestCatalog.Create("GLUC",   "Fasting Blood Glucose",       SampleType.Blood, 20m,  unit: "mg/dL",  refMin: 70m,  refMax: 100m),
                LabTestCatalog.Create("LIPID",  "Lipid Panel",                 SampleType.Blood, 50m,  unit: "mg/dL"),
                LabTestCatalog.Create("TSH",    "Thyroid Stimulating Hormone", SampleType.Blood, 40m,  unit: "mIU/L",  refMin: 0.4m, refMax: 4.0m),
                LabTestCatalog.Create("UA",     "Urinalysis",                  SampleType.Urine, 25m),
                LabTestCatalog.Create("UCREAT", "Urine Creatinine",            SampleType.Urine, 30m,  unit: "mg/dL"),
                LabTestCatalog.Create("COVID",  "COVID-19 PCR",                SampleType.Saliva,80m),
            };
            labDb.LabTestCatalog.AddRange(tests);
            await labDb.SaveChangesAsync();
        }

        // ── 8. Seed demo notifications ────────────────────────────────────────
        var notificationsDb = sp.GetRequiredService<NotificationsDbContext>();
        if (!await notificationsDb.Notifications.AnyAsync())
        {
            Notification Make(Guid recipient, NotificationType type, string title, string body, string actionUrl, string refType)
            {
                var n = Notification.Create(
                    org.Id, recipient, type, title, body,
                    NotificationChannel.InApp,
                    actionUrl, referenceId: org.Id.ToString(), referenceType: refType);
                n.MarkSent();
                return n;
            }

            notificationsDb.Notifications.AddRange(new[]
            {
                Make(orgAdmin.Id, NotificationType.SystemAlert,
                    "Organization activated",
                    "Riverside Medical Center has been approved and is now active on MediSphere.",
                    "/settings", "Organization"),
                Make(doctor.Id, NotificationType.AppointmentReminder,
                    "Upcoming appointment today",
                    "You have a scheduled patient visit at 10:30 AM. Review the chart before the encounter.",
                    "/appointments", "Appointment"),
                Make(receptionist.Id, NotificationType.AppointmentConfirmed,
                    "New appointment booked",
                    "An appointment was booked for Emily Johnson with Dr. Michael Chen.",
                    "/appointments", "Appointment"),
                Make(patientUser.Id, NotificationType.General,
                    "Welcome to MediSphere",
                    "Your patient portal is ready. You can view appointments, records and invoices here.",
                    "/portal", "Portal"),
            });
            await notificationsDb.SaveChangesAsync();
        }

        logger.LogInformation("Seeding complete. Demo org id: {OrgId}", org.Id);
    }
}
