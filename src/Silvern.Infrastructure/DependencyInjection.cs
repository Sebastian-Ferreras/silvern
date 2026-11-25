using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Infrastructure.Persistence;
using Silvern.Infrastructure.Persistence.Repositories;
using Silvern.Infrastructure.Security;

namespace Silvern.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "DefaultConnection";
    private const string MissingConnectionStringMessage = "Falta la cadena de conexion DefaultConnection";
    private const string InvalidJwtKeyMessage = "Falta Jwt__Key o tiene menos de 32 caracteres; definala en el archivo .env o como variable de entorno";
    private const string InvalidJwtSettingsMessage = "La configuracion Jwt requiere Issuer, Audience y ExpirationMinutes mayor que cero";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(MissingConnectionStringMessage);

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Key) && options.Key.Length >= JwtOptions.MinKeyLength,
                InvalidJwtKeyMessage)
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Issuer)
                    && !string.IsNullOrWhiteSpace(options.Audience)
                    && options.ExpirationMinutes > 0,
                InvalidJwtSettingsMessage)
            .ValidateOnStart();

        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}
