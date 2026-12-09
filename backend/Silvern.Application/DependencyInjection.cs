using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Silvern.Application.Interfaces.Services;
using Silvern.Application.Services;
using Silvern.Application.Validators.Auth;

namespace Silvern.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IIncomeService, IncomeService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<ISummaryService, SummaryService>();

        return services;
    }
}
