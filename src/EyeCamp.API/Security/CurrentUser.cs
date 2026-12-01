using System.Security.Claims;
using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Users.Roles;
using EyeCamp.Application.Security;
using EyeCamp.Application.Security.Authorization;
using EyeCamp.Application.Security.Exceptions;
using EyeCamp.Application.Security.Token;
using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.API.Security;

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private IReadOnlySet<string>? _permissions;

    private ClaimsPrincipal Principal =>
        httpContextAccessor.HttpContext?.User is { Identity.IsAuthenticated: true } principal
            ? principal
            : throw SecurityExceptions.NotAuthenticated();

    public Guid UserId => ReadGuidClaim(AuthClaimTypes.UserId);

    public Guid OrganizationId => ReadGuidClaim(AuthClaimTypes.OrganizationId);

    public IReadOnlyCollection<RoleName> Roles =>
        Principal
            .FindAll(AuthClaimTypes.Role)
            .Select(claim => RoleCodes.TryParse(claim.Value, out var role) ? (RoleName?)role : null)
            .Where(role => role.HasValue)
            .Select(role => role!.Value)
            .ToArray();

    public bool HasPermission(string permission) =>
        (_permissions ??= RolePermissionMap.GetPermissions(Roles)).Contains(permission);

    private Guid ReadGuidClaim(string claimType)
    {
        var claim = Principal.FindFirst(claimType);
        return claim is not null && Guid.TryParse(claim.Value, out var value)
            ? value
            : throw SecurityExceptions.NotAuthenticated();
    }
}
