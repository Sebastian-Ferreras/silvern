using FluentValidation;
using Silvern.Application.DTOs.Request.Expenses;

namespace Silvern.Application.Validators.Expenses;

public class UpdateExpenseRequestValidator : AbstractValidator<UpdateExpenseRequest>
{
    private const string AmountRequiredMessage = "El monto es obligatorio";
    private const string AmountPositiveMessage = "El monto debe ser mayor que cero";
    private const string AmountPrecisionMessage = "El monto admite hasta {ExpectedPrecision} dígitos y {ExpectedScale} decimales";
    private const string DateRequiredMessage = "La fecha es obligatoria";
    private const string DescriptionLengthMessage = "La descripción no puede superar los {MaxLength} caracteres";
    private const string CategoryRequiredMessage = "La categoría es obligatoria";
    private const string PaymentMethodRequiredMessage = "El método de pago es obligatorio";
    private const string PaymentMethodInvalidMessage = "El método de pago no es válido";

    public UpdateExpenseRequestValidator()
    {
        RuleFor(request => request.Amount)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(AmountRequiredMessage)
            .GreaterThan(0).WithMessage(AmountPositiveMessage)
            .PrecisionScale(ExpenseValidationRules.AmountPrecision, ExpenseValidationRules.AmountScale, true)
            .WithMessage(AmountPrecisionMessage);

        RuleFor(request => request.Date)
            .NotNull().WithMessage(DateRequiredMessage);

        RuleFor(request => request.Description)
            .MaximumLength(ExpenseValidationRules.DescriptionMaxLength).WithMessage(DescriptionLengthMessage);

        RuleFor(request => request.CategoryId)
            .NotNull().WithMessage(CategoryRequiredMessage);

        RuleFor(request => request.PaymentMethod)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(PaymentMethodRequiredMessage)
            .IsInEnum().WithMessage(PaymentMethodInvalidMessage);
    }
}
