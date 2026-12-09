using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Schools;
using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Teams;
using EyeCamp.Application.Modules.Users;
using EyeCamp.Application.Security.Authorization.Grants;
using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.Application.Security.Authorization;

public static class RolePermissionMap
{
    private static readonly IReadOnlyDictionary<
        RoleName,
        IReadOnlyCollection<string>
    > PermissionsByRole = new Dictionary<RoleName, IReadOnlyCollection<string>>
    {
        [RoleName.RegistrationOperator] = FieldRoleGrants.RegistrationOperator,
        [RoleName.VisionTechnician] = FieldRoleGrants.VisionTechnician,
        [RoleName.Doctor] = FieldRoleGrants.Doctor,
        [RoleName.PrescriptionSpecialist] = FieldRoleGrants.PrescriptionSpecialist,
        [RoleName.TeamAdministrator] = [TeamPermissions.ManageMembers],
        [RoleName.OrganizationAdministrator] = OrganizationAdministratorGrants.Permissions,
        [RoleName.CampCoordinator] = CampCoordinatorGrants.Permissions,
        [RoleName.ClinicalSupervisor] = [],
        [RoleName.ReportingUser] = [],
        [RoleName.Auditor] = [],
        [RoleName.ReferralCoordinator] = [],
        [RoleName.SpectacleDistributionCoordinator] = [],
    };

    static RolePermissionMap()
    {
        var duplicates = PermissionCatalog
            .All.GroupBy(permission => permission)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();
        if (duplicates.Length > 0)
        {
            throw new InvalidOperationException(
                $"Permission catalog contains duplicates: {string.Join(", ", duplicates)}."
            );
        }

        var missingRoles = Enum.GetValues<RoleName>().Except(PermissionsByRole.Keys).ToArray();
        if (missingRoles.Length > 0)
        {
            throw new InvalidOperationException(
                $"Role permission map has no entry for: {string.Join(", ", missingRoles)}."
            );
        }

        var unknownPermissions = PermissionsByRole
            .Values.SelectMany(permissions => permissions)
            .Except(PermissionCatalog.All)
            .ToArray();
        if (unknownPermissions.Length > 0)
        {
            throw new InvalidOperationException(
                $"Role permission map contains uncatalogued permissions: {string.Join(", ", unknownPermissions)}."
            );
        }

        var ungrantedPermissions = PermissionCatalog
            .All.Except(PermissionsByRole.Values.SelectMany(permissions => permissions))
            .ToArray();
        if (ungrantedPermissions.Length > 0)
        {
            throw new InvalidOperationException(string.Join(", ", ungrantedPermissions));
        }
    }

    public static void Validate() { }

    public static IReadOnlySet<string> GetPermissions(IEnumerable<RoleName> roles) =>
        roles
            .Where(PermissionsByRole.ContainsKey)
            .SelectMany(role => PermissionsByRole[role])
            .ToHashSet(StringComparer.Ordinal);
}
