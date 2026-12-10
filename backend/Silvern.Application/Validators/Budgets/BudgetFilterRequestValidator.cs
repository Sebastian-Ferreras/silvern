using FluentValidation;
using Silvern.Application.DTOs.Request.Budgets;
using Silvern.Application.Validators.Common;

namespace Silvern.Application.Validators.Budgets;

public class BudgetFilterRequestValidator : AbstractValidator<BudgetFilterRequest>
{
    private const string YearRangeMessage = "El año debe estar entre {From} y {To}";
    private const string MonthRangeMessage = "El mes debe estar entre {From} y {To}";

    public BudgetFilterRequestValidator()
    {
        Include(new PaginationParamsValidator());

        RuleFor(request => request.Year)
            .InclusiveBetween(BudgetValidationRules.MinYear, BudgetValidationRules.MaxYear)
            .WithMessage(YearRangeMessage)
            .When(request => request.Year.HasValue);

        RuleFor(request => request.Month)
            .InclusiveBetween(BudgetValidationRules.MinMonth, BudgetValidationRules.MaxMonth)
            .WithMessage(MonthRangeMessage)
            .When(request => request.Month.HasValue);
    }
}
