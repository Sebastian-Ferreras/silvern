using System.Text;
using FluentValidation;
using Silvern.Application.DTOs.Request.Auth;

namespace Silvern.Application.Validators.Auth;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    private const string NameRequiredMessage = "El nombre es obligatorio";
    private const string NameLengthMessage = "El nombre debe tener entre {MinLength} y {MaxLength} caracteres";
    private const string EmailRequiredMessage = "El correo es obligatorio";
    private const string EmailInvalidMessage = "El correo no tiene un formato válido";
    private const string EmailLengthMessage = "El correo no puede superar los {MaxLength} caracteres";
    private const string PasswordRequiredMessage = "La contraseña es obligatoria";
    private const string PasswordMinLengthMessage = "La contraseña debe tener al menos {MinLength} caracteres";
    private const string PasswordMaxBytesMessage = "La contraseña es demasiado larga";
    private const string PasswordLetterMessage = "La contraseña debe incluir al menos una letra";
    private const string PasswordDigitMessage = "La contraseña debe incluir al menos un número";

    public RegisterRequestValidator()
    {
        // DependentRules: si el campo falta solo se informa que es obligatorio, sin sumar los errores de formato
        RuleFor(request => request.Name)
            .NotEmpty().WithMessage(NameRequiredMessage)
            .DependentRules(() => RuleFor(request => request.Name)
                .Length(AuthValidationRules.NameMinLength, AuthValidationRules.NameMaxLength).WithMessage(NameLengthMessage));

        RuleFor(request => request.Email)
            .NotEmpty().WithMessage(EmailRequiredMessage)
            .DependentRules(() => RuleFor(request => request.Email)
                .MaximumLength(AuthValidationRules.EmailMaxLength).WithMessage(EmailLengthMessage)
                .EmailAddress().WithMessage(EmailInvalidMessage));

        RuleFor(request => request.Password)
            .NotEmpty().WithMessage(PasswordRequiredMessage)
            .DependentRules(() => RuleFor(request => request.Password)
                .MinimumLength(AuthValidationRules.PasswordMinLength).WithMessage(PasswordMinLengthMessage)
                .Must(FitsMaxBytes).WithMessage(PasswordMaxBytesMessage)
                .Must(password => ContainsAny(password, char.IsLetter)).WithMessage(PasswordLetterMessage)
                .Must(password => ContainsAny(password, char.IsDigit)).WithMessage(PasswordDigitMessage));
    }

    private static bool FitsMaxBytes(string? password)
    {
        return password is null || Encoding.UTF8.GetByteCount(password) <= AuthValidationRules.PasswordMaxBytes;
    }

    private static bool ContainsAny(string? password, Func<char, bool> predicate)
    {
        return password is not null && password.Any(predicate);
    }
}
