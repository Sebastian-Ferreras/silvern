using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Silvern.Application.Exceptions;
using Silvern.Domain.Exceptions;
// Evita la ambiguedad con System.ComponentModel.DataAnnotations.ValidationException
using ValidationException = Silvern.Application.Exceptions.ValidationException;

namespace Silvern.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private const string ValidationErrorsKey = "errors";
    private const string BadRequestTitle = "La solicitud no es válida";
    private const string UnauthorizedTitle = "No autorizado";
    private const string NotFoundTitle = "Recurso no encontrado";
    private const string ConflictTitle = "Conflicto con el estado actual";
    private const int ClientClosedRequestStatusCode = 499;
    private const string UnexpectedErrorTitle = "Ocurrió un error inesperado";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // El cliente cerro la conexion: no es un error del servidor, asi que no se registra ni se escribe cuerpo
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            httpContext.Response.StatusCode = ClientClosedRequestStatusCode;
            return true;
        }

        var problemDetails = CreateProblemDetails(exception);

        if (problemDetails.Status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Error no controlado al procesar {Path}", httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = problemDetails.Status!.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }

    private static ProblemDetails CreateProblemDetails(Exception exception)
    {
        var problemDetails = exception switch
        {
            ValidationException or BusinessRuleException => Create(StatusCodes.Status400BadRequest, BadRequestTitle, exception.Message),
            UnauthorizedException => Create(StatusCodes.Status401Unauthorized, UnauthorizedTitle, exception.Message),
            NotFoundException => Create(StatusCodes.Status404NotFound, NotFoundTitle, exception.Message),
            ConflictException => Create(StatusCodes.Status409Conflict, ConflictTitle, exception.Message),
            // Sin detalle en el 500 para no filtrar mensajes internos al cliente
            _ => Create(StatusCodes.Status500InternalServerError, UnexpectedErrorTitle, null)
        };

        if (exception is ValidationException validationException)
        {
            problemDetails.Extensions[ValidationErrorsKey] = validationException.Errors;
        }

        return problemDetails;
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
