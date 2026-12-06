using Shouldly;
using Silvern.Application.DTOs.Request.Expenses;
using Silvern.Application.Validators.Expenses;
using Silvern.Domain.Enums;

namespace Silvern.UnitTests.Validators;

public class UpdateExpenseRequestValidatorTests
{
    private readonly UpdateExpenseRequestValidator _validator = new();

    private static UpdateExpenseRequest ValidRequest(
        decimal? amount = 12.5m,
        DateOnly? date = null,
        string? description = "Almuerzo",
        int? categoryId = 1,
        PaymentMethod? paymentMethod = PaymentMethod.Card)
    {
        return new UpdateExpenseRequest(amount, date ?? new DateOnly(2026, 12, 5), description, categoryId, paymentMethod);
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
        error.PropertyName.ShouldBe(nameof(UpdateExpenseRequest.Amount));
        error.ErrorMessage.ShouldBe("El monto es obligatorio");
    }

    [Fact]
    public async Task Validate_MissingDate_ReturnsSingleRequiredError()
    {
        var request = new UpdateExpenseRequest(12.5m, null, null, 1, PaymentMethod.Cash);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateExpenseRequest.Date));
        error.ErrorMessage.ShouldBe("La fecha es obligatoria");
    }

    [Fact]
    public async Task Validate_MissingCategory_ReturnsSingleRequiredError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(categoryId: null), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateExpenseRequest.CategoryId));
        error.ErrorMessage.ShouldBe("La categoría es obligatoria");
    }

    [Fact]
    public async Task Validate_MissingPaymentMethod_ReturnsSingleRequiredError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(paymentMethod: null), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateExpenseRequest.PaymentMethod));
        error.ErrorMessage.ShouldBe("El método de pago es obligatorio");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public async Task Validate_NonPositiveAmount_ReturnsPositiveError(double amount)
    {
        var result = await _validator.ValidateAsync(ValidRequest(amount: (decimal)amount), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateExpenseRequest.Amount));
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
        error.PropertyName.ShouldBe(nameof(UpdateExpenseRequest.Amount));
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
    [InlineData(ExpenseValidationRules.DescriptionMaxLength)]
    public async Task Validate_DescriptionWithinLimit_HasNoErrors(int length)
    {
        var result = await _validator.ValidateAsync(ValidRequest(description: new string('a', length)), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_DescriptionTooLong_ReturnsLengthError()
    {
        var description = new string('a', ExpenseValidationRules.DescriptionMaxLength + 1);

        var result = await _validator.ValidateAsync(ValidRequest(description: description), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateExpenseRequest.Description));
        error.ErrorMessage.ShouldBe("La descripción no puede superar los 200 caracteres");
    }

    [Fact]
    public async Task Validate_PaymentMethodOutsideEnum_ReturnsInvalidError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(paymentMethod: (PaymentMethod)99), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateExpenseRequest.PaymentMethod));
        error.ErrorMessage.ShouldBe("El método de pago no es válido");
    }
}
