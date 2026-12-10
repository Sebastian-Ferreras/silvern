using FluentValidation;
using Silvern.Application.DTOs.Request.Expenses;
using Silvern.Application.Validators.Common;

namespace Silvern.Application.Validators.Expenses;

public class ExpenseFilterRequestValidator : AbstractValidator<ExpenseFilterRequest>
{
    private const string DateRangeMessage = "La fecha inicial no puede ser posterior a la fecha final";
    private const string PaymentMethodInvalidMessage = "El método de pago no es válido";

    public ExpenseFilterRequestValidator()
    {
        Include(new PaginationParamsValidator());

        RuleFor(request => request.From)
            .LessThanOrEqualTo(request => request.To!.Value).WithMessage(DateRangeMessage)
            .When(request => request.From.HasValue && request.To.HasValue);

        RuleFor(request => request.PaymentMethod)
            .IsInEnum().WithMessage(PaymentMethodInvalidMessage);
    }
}
