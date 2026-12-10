using FluentValidation;
using Silvern.Application.DTOs.Request.Categories;

namespace Silvern.Application.Validators.Categories;

public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    private const string NameRequiredMessage = "El nombre es obligatorio";
    private const string NameLengthMessage = "El nombre no puede superar los {MaxLength} caracteres";

    public CreateCategoryRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty().WithMessage(NameRequiredMessage)
            .DependentRules(() => RuleFor(request => request.Name)
                .MaximumLength(CategoryValidationRules.NameMaxLength).WithMessage(NameLengthMessage));
    }
}
