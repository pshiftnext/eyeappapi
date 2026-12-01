using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.Application.Security;

public interface ICurrentUser
{
    Guid UserId { get; }

    Guid OrganizationId { get; }

    IReadOnlyCollection<RoleName> Roles { get; }

    bool HasPermission(string permission);
}
