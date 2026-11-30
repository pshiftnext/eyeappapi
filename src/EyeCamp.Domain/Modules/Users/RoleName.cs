namespace EyeCamp.Domain.Modules.Users;

// Member names may be renamed. Persistence and the API use RoleCodes, never the member name.
public enum RoleName
{
    RegistrationOperator,
    VisionTechnician,
    Doctor,
    PrescriptionSpecialist,
    TeamAdministrator,
    OrganizationAdministrator,
    CampCoordinator,
    ClinicalSupervisor,
    ReportingUser,
    Auditor,
    ReferralCoordinator,
    SpectacleDistributionCoordinator,
}
