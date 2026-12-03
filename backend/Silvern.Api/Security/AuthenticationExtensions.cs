using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Silvern.Infrastructure.Security;

namespace Silvern.Api.Security;

public static class AuthenticationExtensions
{
    private const string UnauthorizedTitle = "No autorizado";
    private const string UnauthorizedDetail = "Debes iniciar sesión para acceder a este recurso";

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        // Se configura con IOptions<JwtOptions> para usar el mismo origen que JwtTokenService
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearerOptions, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                // Sin esto "sub" llega como ClaimTypes.NameIdentifier y CurrentUserService no lo encuentra
                bearerOptions.MapInboundClaims = false;
                bearerOptions.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
                bearerOptions.Events = new JwtBearerEvents
                {
                    OnChallenge = WriteUnauthorizedProblemAsync
                };
            });

        return services;
    }

    private static async Task WriteUnauthorizedProblemAsync(JwtBearerChallengeContext context)
    {
        // Sin esto el 401 sale con el cuerpo vacio; se responde como el resto de errores de la API
        context.HandleResponse();

        var httpContext = context.HttpContext;
        httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
        httpContext.Response.Headers.WWWAuthenticate = JwtBearerDefaults.AuthenticationScheme;

        var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();

        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = UnauthorizedTitle,
                Detail = UnauthorizedDetail
            }
        });
    }
}
