using FluentValidation;
using Silvern.Application.DTOs.Request.Budgets;

namespace Silvern.Application.Validators.Budgets;

public class UpdateBudgetRequestValidator : AbstractValidator<UpdateBudgetRequest>
{
    private const string CategoryRequiredMessage = "La categoría es obligatoria";
    private const string YearRequiredMessage = "El año es obligatorio";
    private const string YearRangeMessage = "El año debe estar entre {From} y {To}";
    private const string MonthRequiredMessage = "El mes es obligatorio";
    private const string MonthRangeMessage = "El mes debe estar entre {From} y {To}";
    private const string LimitRequiredMessage = "El límite es obligatorio";
    private const string LimitPositiveMessage = "El límite debe ser mayor que cero";
    private const string LimitPrecisionMessage = "El límite admite hasta {ExpectedPrecision} dígitos y {ExpectedScale} decimales";

    public UpdateBudgetRequestValidator()
    {
        RuleFor(request => request.CategoryId)
            .NotNull().WithMessage(CategoryRequiredMessage);

        RuleFor(request => request.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(YearRequiredMessage)
            .InclusiveBetween(BudgetValidationRules.MinYear, BudgetValidationRules.MaxYear)
            .WithMessage(YearRangeMessage);

        RuleFor(request => request.Month)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(MonthRequiredMessage)
            .InclusiveBetween(BudgetValidationRules.MinMonth, BudgetValidationRules.MaxMonth)
            .WithMessage(MonthRangeMessage);

        RuleFor(request => request.LimitAmount)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(LimitRequiredMessage)
            .GreaterThan(0).WithMessage(LimitPositiveMessage)
            .PrecisionScale(BudgetValidationRules.LimitPrecision, BudgetValidationRules.LimitScale, true)
            .WithMessage(LimitPrecisionMessage);
    }
}
