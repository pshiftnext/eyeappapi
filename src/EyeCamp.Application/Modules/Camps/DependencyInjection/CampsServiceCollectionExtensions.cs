using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.Modules.Camps.DependencyInjection;

public static class CampsServiceCollectionExtensions
{
    public static IServiceCollection AddCamps(this IServiceCollection services)
    {
        services.AddScoped<CampService>();
        return services;
    }
}
