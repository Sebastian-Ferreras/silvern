using Shouldly;
using Silvern.Application.DTOs.Request.Incomes;
using Silvern.Application.Validators.Incomes;

namespace Silvern.UnitTests.Validators;

public class CreateIncomeRequestValidatorTests
{
    private readonly CreateIncomeRequestValidator _validator = new();

    private static CreateIncomeRequest ValidRequest(
        decimal? amount = 12.5m,
        DateOnly? date = null,
        string? source = "Salario",
        string? description = "Pago mensual")
    {
        return new CreateIncomeRequest(amount, date ?? new DateOnly(2026, 12, 5), source, description);
    }

    [Fact]
    public async Task Validate_ValidRequest_HasNoErrors()
    {
        var result = await _validator.ValidateAsync(ValidRequest(), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_NullDescription_HasNoErrors()
    {
        var result = await _validator.ValidateAsync(ValidRequest(description: null), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_MissingAmount_ReturnsSingleRequiredError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(amount: null), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(CreateIncomeRequest.Amount));
        error.ErrorMessage.ShouldBe("El monto es obligatorio");
    }

    [Fact]
    public async Task Validate_MissingDate_ReturnsSingleRequiredError()
    {
        var request = new CreateIncomeRequest(12.5m, null, "Salario", null);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(CreateIncomeRequest.Date));
        error.ErrorMessage.ShouldBe("La fecha es obligatoria");
    }

    [Fact]
    public async Task Validate_MissingSource_ReturnsSingleRequiredError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(source: null), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(CreateIncomeRequest.Source));
        error.ErrorMessage.ShouldBe("La fuente es obligatoria");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_EmptyOrWhitespaceSource_ReturnsSingleRequiredError(string source)
    {
        var result = await _validator.ValidateAsync(ValidRequest(source: source), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(CreateIncomeRequest.Source));
        error.ErrorMessage.ShouldBe("La fuente es obligatoria");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public async Task Validate_NonPositiveAmount_ReturnsPositiveError(double amount)
    {
        var result = await _validator.ValidateAsync(ValidRequest(amount: (decimal)amount), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(CreateIncomeRequest.Amount));
        error.ErrorMessage.ShouldBe("El monto debe ser mayor que cero");
    }

    [Fact]
    public async Task Validate_MinimumAmount_HasNoErrors()
    {
        var result = await _validator.ValidateAsync(ValidRequest(amount: 0.01m), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_AmountWithMoreThanTwoDecimals_ReturnsPrecisionError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(amount: 1.005m), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(CreateIncomeRequest.Amount));
        error.ErrorMessage.ShouldBe("El monto admite hasta 18 dígitos y 2 decimales");
    }

    [Fact]
    public async Task Validate_AmountWithTrailingZeros_HasNoErrors()
    {
        var result = await _validator.ValidateAsync(ValidRequest(amount: 12.500m), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(IncomeValidationRules.SourceMaxLength)]
    public async Task Validate_SourceWithinLimit_HasNoErrors(int length)
    {
        var result = await _validator.ValidateAsync(ValidRequest(source: new string('a', length)), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_SourceTooLong_ReturnsLengthError()
    {
        var source = new string('a', IncomeValidationRules.SourceMaxLength + 1);

        var result = await _validator.ValidateAsync(ValidRequest(source: source), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(CreateIncomeRequest.Source));
        error.ErrorMessage.ShouldBe("La fuente no puede superar los 100 caracteres");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(IncomeValidationRules.DescriptionMaxLength)]
    public async Task Validate_DescriptionWithinLimit_HasNoErrors(int length)
    {
        var result = await _validator.ValidateAsync(ValidRequest(description: new string('a', length)), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_DescriptionTooLong_ReturnsLengthError()
    {
        var description = new string('a', IncomeValidationRules.DescriptionMaxLength + 1);

        var result = await _validator.ValidateAsync(ValidRequest(description: description), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(CreateIncomeRequest.Description));
        error.ErrorMessage.ShouldBe("La descripción no puede superar los 200 caracteres");
    }
}
