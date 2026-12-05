using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.Application.Modules.Users;

public sealed record UserStaffingReference(
    Guid UserId,
    bool IsActive,
    IReadOnlyCollection<RoleName> Roles
);
