using EyeCamp.Application.Security.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace EyeCamp.API.Security.Authorization;

internal sealed class ForbiddenAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult
    )
    {
        if (authorizeResult.Forbidden)
        {
            throw SecurityExceptions.PermissionDenied();
        }

        return _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }
}
