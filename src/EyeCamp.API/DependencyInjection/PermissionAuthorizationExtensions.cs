using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Security.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace EyeCamp.API.DependencyInjection;

public static class PermissionAuthorizationExtensions
{
    public static IServiceCollection AddPermissionAuthorization(this IServiceCollection services)
    {
        RolePermissionMap.Validate();
        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
            foreach (var permission in PermissionCatalog.All)
            {
                options.AddPolicy(permission, policy =>
                    policy
                        .RequireAuthenticatedUser()
                        .AddRequirements(new PermissionRequirement(permission))
                );
            }
        });
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddScoped<
            IAuthorizationMiddlewareResultHandler,
            ForbiddenAuthorizationResultHandler
        >();
        return services;
    }
}
