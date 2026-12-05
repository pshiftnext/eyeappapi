using EyeCamp.Application.Modules.Teams.Lookup;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Modules.Teams.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.Modules.Teams.DependencyInjection;

public static class TeamsServiceCollectionExtensions
{
    public static IServiceCollection AddTeams(this IServiceCollection services)
    {
        services.AddScoped<TeamScope>();
        services.AddScoped<ITeamScope>(serviceProvider =>
            serviceProvider.GetRequiredService<TeamScope>()
        );
        services.AddScoped<TeamScopeLoader>();
        services.AddScoped<TeamService>();
        services.AddScoped<TeamMembershipService>();
        services.AddScoped<ITeamLookup, TeamLookup>();
        return services;
    }
}
