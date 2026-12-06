using FluentValidation;
using Silvern.Application.DTOs.Request.Incomes;
using Silvern.Application.Validators.Common;

namespace Silvern.Application.Validators.Incomes;

public class IncomeFilterRequestValidator : AbstractValidator<IncomeFilterRequest>
{
    private const string DateRangeMessage = "La fecha inicial no puede ser posterior a la fecha final";

    public IncomeFilterRequestValidator()
    {
        Include(new PaginationParamsValidator());

        RuleFor(request => request.From)
            .LessThanOrEqualTo(request => request.To!.Value).WithMessage(DateRangeMessage)
            .When(request => request.From.HasValue && request.To.HasValue);
    }
}
