using EyeCamp.Application.Security;
using Microsoft.AspNetCore.Authorization;

namespace EyeCamp.API.Security.Authorization;

internal sealed class PermissionAuthorizationHandler(ICurrentUser currentUser)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement
    )
    {
        if (
            context.User.Identity?.IsAuthenticated == true
            && currentUser.HasPermission(requirement.Permission)
        )
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
