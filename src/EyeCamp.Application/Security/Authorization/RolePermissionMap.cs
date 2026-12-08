using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Schools;
using EyeCamp.Application.Modules.Screening;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Teams;
using EyeCamp.Application.Modules.Users;
using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.Application.Security.Authorization;

public static class RolePermissionMap
{
    private static readonly IReadOnlyDictionary<RoleName, string[]> PermissionsByRole =
        new Dictionary<RoleName, string[]>
        {
            [RoleName.RegistrationOperator] =
            [
                ScreeningPermissions.Stage1Manage,
                ScreeningPermissions.Stage1View,
            ],
            [RoleName.VisionTechnician] = [ScreeningPermissions.Stage1View],
            [RoleName.Doctor] = [ScreeningPermissions.Stage1View],
            [RoleName.PrescriptionSpecialist] = [ScreeningPermissions.Stage1View],
            [RoleName.TeamAdministrator] = [TeamPermissions.ManageMembers],
            [RoleName.OrganizationAdministrator] =
            [
                UserPermissions.View,
                UserPermissions.Create,
                UserPermissions.Edit,
                UserPermissions.Deactivate,
                UserPermissions.ChangeRole,
                TeamPermissions.View,
                TeamPermissions.Create,
                TeamPermissions.Edit,
                TeamPermissions.Deactivate,
                TeamPermissions.ViewMembers,
                TeamPermissions.ManageMembers,
                TeamPermissions.AccessAllTeams,
                SchoolPermissions.View,
                SchoolPermissions.Create,
                SchoolPermissions.Edit,
                SchoolPermissions.Archive,
                StudentPermissions.View,
                StudentPermissions.Create,
                StudentPermissions.Edit,
                StudentPermissions.Archive,
                StudentPermissions.Import,
                CampPermissions.View,
                CampPermissions.Create,
                CampPermissions.Edit,
                CampPermissions.Start,
                CampPermissions.Cancel,
                CampPermissions.ManageTeams,
            ],
            [RoleName.CampCoordinator] =
            [
                TeamPermissions.View,
                TeamPermissions.ViewMembers,
                TeamPermissions.AccessAllTeams,
                SchoolPermissions.View,
                StudentPermissions.View,
                StudentPermissions.Create,
                StudentPermissions.Edit,
                StudentPermissions.Archive,
                StudentPermissions.Import,
                CampPermissions.View,
                CampPermissions.Create,
                CampPermissions.Edit,
                CampPermissions.Start,
                CampPermissions.Cancel,
                CampPermissions.ManageTeams,
            ],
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
    }

    public static void Validate() { }

    public static IReadOnlySet<string> GetPermissions(IEnumerable<RoleName> roles) =>
        roles
            .Where(PermissionsByRole.ContainsKey)
            .SelectMany(role => PermissionsByRole[role])
            .ToHashSet(StringComparer.Ordinal);
}
