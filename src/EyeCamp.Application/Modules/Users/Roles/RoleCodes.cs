using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.Application.Modules.Users.Roles;

public static class RoleCodes
{
    private static readonly IReadOnlyDictionary<RoleName, string> Codes = new Dictionary<
        RoleName,
        string
    >
    {
        [RoleName.RegistrationOperator] = "registration_operator",
        [RoleName.VisionTechnician] = "vision_technician",
        [RoleName.Doctor] = "doctor",
        [RoleName.PrescriptionSpecialist] = "prescription_specialist",
        [RoleName.TeamAdministrator] = "team_administrator",
        [RoleName.OrganizationAdministrator] = "organization_administrator",
        [RoleName.CampCoordinator] = "camp_coordinator",
        [RoleName.ClinicalSupervisor] = "clinical_supervisor",
        [RoleName.ReportingUser] = "reporting_user",
        [RoleName.Auditor] = "auditor",
        [RoleName.ReferralCoordinator] = "referral_coordinator",
        [RoleName.SpectacleDistributionCoordinator] = "spectacle_distribution_coordinator",
    };

    private static readonly IReadOnlyDictionary<string, RoleName> RolesByCode;

    static RoleCodes()
    {
        var missingRoles = Enum.GetValues<RoleName>().Except(Codes.Keys).ToArray();
        if (missingRoles.Length > 0)
        {
            throw new InvalidOperationException(
                $"Role codes are missing for: {string.Join(", ", missingRoles)}."
            );
        }

        RolesByCode = Codes.ToDictionary(
            pair => pair.Value,
            pair => pair.Key,
            StringComparer.Ordinal
        );
    }

    public static string Get(RoleName role) =>
        Codes.TryGetValue(role, out var code)
            ? code
            : throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown role.");

    public static bool TryParse(string? code, out RoleName role)
    {
        if (code is not null && RolesByCode.TryGetValue(code, out role))
        {
            return true;
        }

        role = default;
        return false;
    }

    public static RoleName ParsePersisted(string code) =>
        TryParse(code, out var role)
            ? role
            : throw new InvalidOperationException($"Unknown role code '{code}'.");
}
