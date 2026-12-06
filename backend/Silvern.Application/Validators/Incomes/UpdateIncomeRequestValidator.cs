using FluentValidation;
using Silvern.Application.DTOs.Request.Incomes;

namespace Silvern.Application.Validators.Incomes;

public class UpdateIncomeRequestValidator : AbstractValidator<UpdateIncomeRequest>
{
    private const string AmountRequiredMessage = "El monto es obligatorio";
    private const string AmountPositiveMessage = "El monto debe ser mayor que cero";
    private const string AmountPrecisionMessage = "El monto admite hasta {ExpectedPrecision} dígitos y {ExpectedScale} decimales";
    private const string DateRequiredMessage = "La fecha es obligatoria";
    private const string SourceRequiredMessage = "La fuente es obligatoria";
    private const string SourceLengthMessage = "La fuente no puede superar los {MaxLength} caracteres";
    private const string DescriptionLengthMessage = "La descripción no puede superar los {MaxLength} caracteres";

    public UpdateIncomeRequestValidator()
    {
        RuleFor(request => request.Amount)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(AmountRequiredMessage)
            .GreaterThan(0).WithMessage(AmountPositiveMessage)
            .PrecisionScale(IncomeValidationRules.AmountPrecision, IncomeValidationRules.AmountScale, true)
            .WithMessage(AmountPrecisionMessage);

        RuleFor(request => request.Date)
            .NotNull().WithMessage(DateRequiredMessage);

        RuleFor(request => request.Source)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(SourceRequiredMessage)
            .MaximumLength(IncomeValidationRules.SourceMaxLength).WithMessage(SourceLengthMessage);

        RuleFor(request => request.Description)
            .MaximumLength(IncomeValidationRules.DescriptionMaxLength).WithMessage(DescriptionLengthMessage);
    }
}
