using EyeCamp.Application.Modules.Teams.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.Modules.Teams.DependencyInjection;

public static class TeamsServiceCollectionExtensions
{
    public static IServiceCollection AddTeams(this IServiceCollection services)
    {
        services.AddScoped<TeamService>();
        return services;
    }
}
