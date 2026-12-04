namespace EyeCamp.API.Middleware;

public static class TeamScopeMiddlewareExtensions
{
    public static IApplicationBuilder UseTeamScope(this IApplicationBuilder builder) =>
        builder.UseMiddleware<TeamScopeMiddleware>();
}
