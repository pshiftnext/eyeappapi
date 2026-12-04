using EyeCamp.Application.Modules.Teams.Scope;

namespace EyeCamp.API.Middleware;

internal sealed class TeamScopeMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, TeamScopeLoader teamScopeLoader)
    {
        if (context.User.Identity?.IsAuthenticated == true)
            await teamScopeLoader.LoadAsync(context.RequestAborted);

        await next(context);
    }
}
