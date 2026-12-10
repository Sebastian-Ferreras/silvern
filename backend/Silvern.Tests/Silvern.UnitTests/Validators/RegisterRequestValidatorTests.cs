using Shouldly;
using Silvern.Application.DTOs.Request.Auth;
using Silvern.Application.Validators.Auth;

namespace Silvern.UnitTests.Validators;

public class RegisterRequestValidatorTests
{
    private const string ValidName = "Usuario Demo";
    private const string ValidEmail = "demo@silvern.test";
    private const string ValidPassword = "Clave1234";

    private readonly RegisterRequestValidator _validator = new();

    private static string[] MessagesFor(FluentValidation.Results.ValidationResult result, string property)
    {
        return result.Errors
            .Where(error => error.PropertyName == property)
            .Select(error => error.ErrorMessage)
            .ToArray();
    }

    [Fact]
    public async Task Validate_ValidData_HasNoErrors()
    {
        var request = new RegisterRequest(ValidName, ValidEmail, ValidPassword);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_EmptyName_ReturnsSingleRequiredError(string? name)
    {
        var request = new RegisterRequest(name, ValidEmail, ValidPassword);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Name)).ShouldBe(["El nombre es obligatorio"]);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(AuthValidationRules.NameMaxLength + 1)]
    public async Task Validate_NameOutOfRange_ReturnsLengthError(int length)
    {
        var request = new RegisterRequest(new string('a', length), ValidEmail, ValidPassword);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Name))
            .ShouldBe(["El nombre debe tener entre 2 y 100 caracteres"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_EmptyEmail_ReturnsSingleRequiredError(string? email)
    {
        var request = new RegisterRequest(ValidName, email, ValidPassword);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Email)).ShouldBe(["El correo es obligatorio"]);
    }

    [Fact]
    public async Task Validate_InvalidEmailFormat_ReturnsFormatError()
    {
        var request = new RegisterRequest(ValidName, "no-es-un-correo", ValidPassword);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Email))
            .ShouldBe(["El correo no tiene un formato válido"]);
    }

    [Fact]
    public async Task Validate_EmailTooLong_ReturnsLengthError()
    {
        var email = new string('a', AuthValidationRules.EmailMaxLength) + "@silvern.test";
        var request = new RegisterRequest(ValidName, email, ValidPassword);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Email))
            .ShouldContain("El correo no puede superar los 254 caracteres");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_EmptyPassword_ReturnsSingleRequiredError(string? password)
    {
        var request = new RegisterRequest(ValidName, ValidEmail, password);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Password)).ShouldBe(["La contraseña es obligatoria"]);
    }

    [Trait("Case", "CP-AUT-03")]
    [Fact]
    public async Task Validate_ShortPassword_ReturnsMinLengthError()
    {
        var request = new RegisterRequest(ValidName, ValidEmail, "abc123");

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Password))
            .ShouldBe(["La contraseña debe tener al menos 8 caracteres"]);
    }

    [Trait("Case", "CP-AUT-03")]
    [Fact]
    public async Task Validate_PasswordWithoutLetter_ReturnsLetterError()
    {
        var request = new RegisterRequest(ValidName, ValidEmail, "12345678");

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Password))
            .ShouldBe(["La contraseña debe incluir al menos una letra"]);
    }

    [Trait("Case", "CP-AUT-03")]
    [Fact]
    public async Task Validate_PasswordWithoutDigit_ReturnsDigitError()
    {
        var request = new RegisterRequest(ValidName, ValidEmail, "abcdefgh");

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Password))
            .ShouldBe(["La contraseña debe incluir al menos un número"]);
    }

    [Fact]
    public async Task Validate_PasswordOverMaxBytes_ReturnsTooLongError()
    {
        var password = "a1" + new string('a', AuthValidationRules.PasswordMaxBytes - 1);
        var request = new RegisterRequest(ValidName, ValidEmail, password);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Password)).ShouldBe(["La contraseña es demasiado larga"]);
    }

    [Fact]
    public async Task Validate_PasswordOverMaxBytesByMultibyteCharacters_ReturnsTooLongError()
    {
        // 40 caracteres de 2 bytes cada uno: pasan el conteo de caracteres pero superan los 72 bytes
        var password = "a1" + new string('ñ', 40);
        var request = new RegisterRequest(ValidName, ValidEmail, password);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        MessagesFor(result, nameof(RegisterRequest.Password)).ShouldBe(["La contraseña es demasiado larga"]);
    }

    [Fact]
    public async Task Validate_PasswordAtMaxBytes_HasNoErrors()
    {
        var password = "a1" + new string('a', AuthValidationRules.PasswordMaxBytes - 2);
        var request = new RegisterRequest(ValidName, ValidEmail, password);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_AllFieldsEmpty_ReturnsOneRequiredErrorPerField()
    {
        var request = new RegisterRequest(null, null, null);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.Errors.Count.ShouldBe(3);
    }
}
