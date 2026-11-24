using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Silvern.Application.Validators.Auth;

namespace Silvern.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

        return services;
    }
}
