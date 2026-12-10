using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Silvern.Api.ExceptionHandling;

namespace Silvern.Api.Extensions;

public static class StatusCodePagesExtensions
{
    private const string NotFoundDetail = "El recurso solicitado no existe";
    private const string MethodNotAllowedTitle = "Método no permitido";
    private const string MethodNotAllowedDetail = "La ruta no admite el método usado";
    private const string UnprocessableRequestTitle = "La solicitud no se pudo procesar";

    public static IApplicationBuilder UseApiStatusCodePages(this IApplicationBuilder app)
    {
        // El enrutador responde 404 y 405 sin pasar por MVC ni por GlobalExceptionHandler, y salen sin cuerpo
        return app.UseStatusCodePages(WriteProblemAsync);
    }

    private static async Task WriteProblemAsync(StatusCodeContext context)
    {
        var httpContext = context.HttpContext;
        var statusCode = httpContext.Response.StatusCode;

        var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();

        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = statusCode switch
            {
                StatusCodes.Status404NotFound => Create(statusCode, ProblemTitles.NotFound, NotFoundDetail),
                StatusCodes.Status405MethodNotAllowed => Create(statusCode, MethodNotAllowedTitle, MethodNotAllowedDetail),
                _ => Create(statusCode, UnprocessableRequestTitle, null)
            }
        });
    }

    private static ProblemDetails Create(int status, string title, string? detail)
    {
        return new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail
        };
    }
}
