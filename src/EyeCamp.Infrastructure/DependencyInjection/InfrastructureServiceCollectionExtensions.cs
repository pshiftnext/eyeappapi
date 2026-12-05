using EyeCamp.Application.Modules.Students.Import;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Application.Security.Token;
using EyeCamp.Infrastructure.Persistence;
using EyeCamp.Infrastructure.Security;
using EyeCamp.Infrastructure.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EyeCamp.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.ConfigureDatabase(configuration);
        services.ConfigureJwtTokenService(configuration);
        services.AddSingleton<IPasswordHashService, Pbkdf2PasswordHashService>();
        services.AddScoped<IRosterWorkbook, ClosedXmlRosterWorkbook>();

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
            options.UseSqlServer(connectionString, sqlOptions =>
                sqlOptions.MigrationsAssembly(
                    typeof(InfrastructureServiceCollectionExtensions).Assembly.GetName().Name!
                )
            );
            options.ReplaceService<IModelCustomizer, EntityConfigurationModelCustomizer>();
        });
        services.AddScoped<IEyeCampDbContext>(serviceProvider =>
            serviceProvider.GetRequiredService<EyeCampDbContext>()
        );
    }

    private static void ConfigureJwtTokenService(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services
            .AddOptions<JwtOptions>()
            .Configure(options =>
            {
                var section = configuration.GetSection(JwtOptions.SectionName);
                options.Issuer = section[nameof(JwtOptions.Issuer)] ?? string.Empty;
                options.Audience = section[nameof(JwtOptions.Audience)] ?? string.Empty;
                options.SigningKey = section[nameof(JwtOptions.SigningKey)] ?? string.Empty;
                int.TryParse(
                    section[nameof(JwtOptions.AccessTokenLifetimeMinutes)],
                    out var lifetimeMinutes
                );
                options.AccessTokenLifetimeMinutes = lifetimeMinutes;
            })
            .Validate(
                options =>
                    !string.IsNullOrWhiteSpace(options.Issuer)
                    && !string.IsNullOrWhiteSpace(options.Audience)
                    && !string.IsNullOrWhiteSpace(options.SigningKey)
                    && options.SigningKey.Length >= 32
                    && options.AccessTokenLifetimeMinutes > 0,
                "Jwt configuration requires Issuer, Audience, a SigningKey of at least 32 characters, and a positive AccessTokenLifetimeMinutes."
            )
            .ValidateOnStart();
        services.AddSingleton(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<JwtOptions>>().Value
        );
        services.AddSingleton<ITokenService, TokenService>();
    }
}
