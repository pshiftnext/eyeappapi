using EyeCamp.Application.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.ConfigureDatabase(configuration);

        return services;
    }

    private static void ConfigureDatabase(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "The 'DefaultConnection' connection string is not configured."
            );
        }

        services.AddDbContext<EyeCampDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                    sqlOptions.MigrationsAssembly(
                        typeof(InfrastructureServiceCollectionExtensions).Assembly.GetName().Name!
                    )
            );
        });
    }
}
