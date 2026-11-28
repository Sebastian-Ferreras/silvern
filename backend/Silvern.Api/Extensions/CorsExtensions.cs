namespace Silvern.Api.Extensions;

public static class CorsExtensions
{
    private const string PolicyName = "Frontend";
    private const string AllowedOriginsKey = "Cors:AllowedOrigins";
    private const string Wildcard = "*";
    private const string InvalidOriginsMessage = "Cors:AllowedOrigins requiere al menos un origen y no admite comodines";

    private static readonly string[] AllowedHeaders = ["Authorization", "Content-Type"];
    private static readonly string[] AllowedMethods = ["GET", "POST", "PUT", "DELETE"];

    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection(AllowedOriginsKey).Get<string[]>() ?? [];

        if (origins.Length == 0 || origins.Any(origin => string.IsNullOrWhiteSpace(origin) || origin.Contains(Wildcard)))
        {
            throw new InvalidOperationException(InvalidOriginsMessage);
        }

        services.AddCors(options => options.AddPolicy(PolicyName, policy => policy
            .WithOrigins(origins)
            .WithHeaders(AllowedHeaders)
            .WithMethods(AllowedMethods)));

        return services;
    }

    public static WebApplication UseFrontendCors(this WebApplication app)
    {
        app.UseCors(PolicyName);

        return app;
    }
}
