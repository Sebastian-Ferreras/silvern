using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Text.Json.Serialization;

namespace Silvern.Api.Extensions;

public static class ControllersExtensions
{
    private const string InvalidBodyTitle = "La solicitud no es válida";
    private const string InvalidBodyDetail = "Los parámetros o el cuerpo de la solicitud no tienen un formato válido";

    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        services.AddControllers()
            // Sin enteros para que un metodo de pago numerico no se acepte por su posicion en el enum
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)))
            .ConfigureApiBehaviorOptions(options =>
            {
                // Los campos se validan con FluentValidation; aqui solo llegan errores de lectura del cuerpo, cuyos mensajes de MVC estan en ingles
                options.InvalidModelStateResponseFactory = context =>
                {
                    var problemDetailsFactory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
                    var problemDetails = problemDetailsFactory.CreateProblemDetails(
                        context.HttpContext,
                        StatusCodes.Status400BadRequest,
                        InvalidBodyTitle,
                        detail: InvalidBodyDetail);

                    return new BadRequestObjectResult(problemDetails);
                };
            });

        return services;
    }
}
