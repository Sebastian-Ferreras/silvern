using FluentValidation;
using Silvern.Application.DTOs.Request.Summary;
using Silvern.Application.Validators.Budgets;

namespace Silvern.Application.Validators.Summary;

public class MonthlySummaryRequestValidator : AbstractValidator<MonthlySummaryRequest>
{
    private const string YearRangeMessage = "El año debe estar entre {From} y {To}";
    private const string MonthRangeMessage = "El mes debe estar entre {From} y {To}";

    public MonthlySummaryRequestValidator()
    {
        RuleFor(request => request.Year)
            .InclusiveBetween(BudgetValidationRules.MinYear, BudgetValidationRules.MaxYear)
            .WithMessage(YearRangeMessage);

        RuleFor(request => request.Month)
            .InclusiveBetween(BudgetValidationRules.MinMonth, BudgetValidationRules.MaxMonth)
            .WithMessage(MonthRangeMessage);
    }
}
