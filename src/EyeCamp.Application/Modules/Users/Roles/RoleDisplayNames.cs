using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.Application.Modules.Users.Roles;

public static class RoleDisplayNames
{
    public static string For(RoleName role) =>
        role switch
        {
            RoleName.RegistrationOperator => "Registration Operator",
            RoleName.VisionTechnician => "Vision Technician / Optometrist",
            RoleName.Doctor => "Doctor / Senior Eye Specialist",
            RoleName.PrescriptionSpecialist => "Prescription & Referral Specialist",
            RoleName.TeamAdministrator => "Team Administrator",
            RoleName.OrganizationAdministrator => "Organization Administrator",
            RoleName.CampCoordinator => "Camp Coordinator",
            RoleName.ClinicalSupervisor => "Clinical Supervisor",
            RoleName.ReportingUser => "Reporting User",
            RoleName.Auditor => "Auditor",
            RoleName.ReferralCoordinator => "Referral Coordinator",
            RoleName.SpectacleDistributionCoordinator => "Spectacle Distribution Coordinator",
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown role."),
        };
}
