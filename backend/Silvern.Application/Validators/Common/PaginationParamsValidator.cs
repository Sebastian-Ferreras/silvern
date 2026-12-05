using FluentValidation;
using Silvern.Application.DTOs.Common;

namespace Silvern.Application.Validators.Common;

public class PaginationParamsValidator : AbstractValidator<PaginationParams>
{
    private const string PageMessage = "La página debe ser mayor o igual a 1";
    private const string PageSizeMessage = "El tamaño de página debe estar entre 1 y {To}";

    public PaginationParamsValidator()
    {
        RuleFor(request => request.Page)
            .GreaterThanOrEqualTo(1).WithMessage(PageMessage);

        RuleFor(request => request.PageSize)
            .InclusiveBetween(1, PaginationParams.MaxPageSize).WithMessage(PageSizeMessage);
    }
}
