using System.Security.Claims;
using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Users.Roles;
using EyeCamp.Application.Security;
using EyeCamp.Application.Security.Exceptions;
using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.API.Security;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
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

    private Guid ReadGuidClaim(string claimType)
    {
        var claim = Principal.FindFirst(claimType);
        return claim is not null && Guid.TryParse(claim.Value, out var value)
            ? value
            : throw SecurityExceptions.NotAuthenticated();
    }
}
