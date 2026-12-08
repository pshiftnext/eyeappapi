using EyeCamp.Application.Modules.Camps.Guards;
using EyeCamp.Application.Modules.Camps.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.Modules.Camps.DependencyInjection;

public static class CampsServiceCollectionExtensions
{
    public static IServiceCollection AddCamps(this IServiceCollection services)
    {
        services.AddScoped<CampService>();
        services.AddScoped<CampTeamService>();
        services.AddScoped<ICampLookup, CampLookup>();
        services.AddScoped<Teams.ITeamChangeGuard, CampTeamChangeGuard>();
        return services;
    }
}
