using Microsoft.OpenApi;

namespace Silvern.Api.Extensions;

public static class SwaggerExtensions
{
    private const string BearerSchemeName = "Bearer";
    private const string BearerFormat = "JWT";
    private const string BearerDescription = "Pega solo el token JWT; Swagger agrega el prefijo Bearer";

    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Silvern API",
                Version = "v1"
            });

            options.AddSecurityDefinition(BearerSchemeName, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = BearerSchemeName,
                BearerFormat = BearerFormat,
                Description = BearerDescription
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(BearerSchemeName, document)] = []
            });
        });

        return services;
    }

    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        return app;
    }
}
