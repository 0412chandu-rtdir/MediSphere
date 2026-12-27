using Microsoft.AspNetCore.Identity;
using MediSphere.Identity.Domain.Enums;

namespace MediSphere.Identity.Infrastructure.Entities;

public class ApplicationRole : IdentityRole<Guid>
{
    public RoleScope Scope { get; set; } = RoleScope.Organization;
    public string? Description { get; set; }

    public ApplicationRole() : base() { }

    public ApplicationRole(string name, RoleScope scope) : base(name)
    {
        Id = Guid.NewGuid();
        NormalizedName = name.ToUpperInvariant();
        Scope = scope;
    }

    public static class Names
    {
        public const string SuperAdmin    = "SuperAdmin";
        public const string OrgAdmin      = "OrgAdmin";
        public const string Doctor        = "Doctor";
        public const string Nurse         = "Nurse";
        public const string Receptionist  = "Receptionist";
        public const string BillingStaff  = "BillingStaff";
        public const string LabTechnician = "LabTechnician";
        public const string Pharmacist    = "Pharmacist";
        public const string Patient       = "Patient";
    }
}
