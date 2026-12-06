using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Silvern.Api.Extensions;

public static class RateLimitingExtensions
{
    public const string AuthPolicyName = "auth";

    private const string PermitLimitKey = "RateLimiting:Auth:PermitLimit";
    private const string WindowSecondsKey = "RateLimiting:Auth:WindowSeconds";
    private const string UnknownClient = "unknown";
    private const string TooManyRequestsType = "https://tools.ietf.org/html/rfc6585#section-4";
    private const string TooManyRequestsTitle = "Demasiados intentos";
    private const string TooManyRequestsDetail = "Superaste el número de intentos permitidos. Inténtalo de nuevo más tarde";
    private const string InvalidConfigurationMessage = "RateLimiting:Auth requiere PermitLimit y WindowSeconds mayores a cero";

    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var permitLimit = configuration.GetValue<int>(PermitLimitKey);
        var windowSeconds = configuration.GetValue<int>(WindowSecondsKey);

        if (permitLimit <= 0 || windowSeconds <= 0)
        {
            throw new InvalidOperationException(InvalidConfigurationMessage);
        }

        var window = TimeSpan.FromSeconds(windowSeconds);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Particion por IP: un cliente que abusa no bloquea a los demas
            options.AddPolicy(AuthPolicyName, httpContext => RateLimitPartition.GetFixedWindowLimiter(
                httpContext.Connection.RemoteIpAddress?.ToString() ?? UnknownClient,
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = window,
                    QueueLimit = 0
                }));

            options.OnRejected = async (context, cancellationToken) =>
            {
                var httpContext = context.HttpContext;

                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    httpContext.Response.Headers.RetryAfter =
                        ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();

                await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    ProblemDetails = new ProblemDetails
                    {
                        Type = TooManyRequestsType,
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = TooManyRequestsTitle,
                        Detail = TooManyRequestsDetail
                    }
                });
            };
        });

        return services;
    }
}
