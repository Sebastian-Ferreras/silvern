using FluentValidation;
using Silvern.Application.DTOs.Request.Auth;

namespace Silvern.Application.Validators.Auth;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    private const string EmailRequiredMessage = "El correo es obligatorio";
    private const string PasswordRequiredMessage = "La contraseña es obligatoria";

    public LoginRequestValidator()
    {
        RuleFor(request => request.Email)
            .NotEmpty().WithMessage(EmailRequiredMessage);

        RuleFor(request => request.Password)
            .NotEmpty().WithMessage(PasswordRequiredMessage);
    }
}
