using EyeCamp.Application.Modules.Users;
using EyeCamp.Application.Modules.Users.Roles;
using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.Application.Modules.Camps;

internal static class CampStaffingPolicy
{
    private static readonly IReadOnlyCollection<RoleName> RequiredRoles =
    [
        RoleName.RegistrationOperator,
        RoleName.VisionTechnician,
        RoleName.Doctor,
        RoleName.PrescriptionSpecialist,
    ];

    public static IReadOnlyCollection<string> GetMissingRoleCodes(IEnumerable<RoleName> roles) =>
        [.. RequiredRoles.Where(role => !roles.Contains(role)).Select(RoleCodes.Get)];
}
