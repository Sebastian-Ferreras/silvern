using Shouldly;
using Silvern.Application.DTOs.Request.Auth;
using Silvern.Application.Validators.Auth;

namespace Silvern.UnitTests.Validators;

public class LoginRequestValidatorTests
{
    private const string ValidEmail = "demo@silvern.test";
    private const string ValidPassword = "Clave1234";

    private readonly LoginRequestValidator _validator = new();

    [Fact]
    public async Task Validate_ValidData_HasNoErrors()
    {
        var request = new LoginRequest(ValidEmail, ValidPassword);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_EmptyEmail_ReturnsSingleRequiredError(string? email)
    {
        var request = new LoginRequest(email, ValidPassword);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.Errors.Select(error => error.ErrorMessage).ShouldBe(["El correo es obligatorio"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_EmptyPassword_ReturnsSingleRequiredError(string? password)
    {
        var request = new LoginRequest(ValidEmail, password);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.Errors.Select(error => error.ErrorMessage).ShouldBe(["La contraseña es obligatoria"]);
    }

    [Fact]
    public async Task Validate_AllFieldsEmpty_ReturnsOneRequiredErrorPerField()
    {
        var request = new LoginRequest(null, null);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.Errors.Count.ShouldBe(2);
    }
}
