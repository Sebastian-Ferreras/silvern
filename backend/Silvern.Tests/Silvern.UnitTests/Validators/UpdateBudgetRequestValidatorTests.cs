using Shouldly;
using Silvern.Application.DTOs.Request.Budgets;
using Silvern.Application.Validators.Budgets;

namespace Silvern.UnitTests.Validators;

public class UpdateBudgetRequestValidatorTests
{
    private readonly UpdateBudgetRequestValidator _validator = new();

    private static UpdateBudgetRequest ValidRequest(
        int? categoryId = 1,
        int? year = 2026,
        int? month = 12,
        decimal? limitAmount = 300.5m)
    {
        return new UpdateBudgetRequest(categoryId, year, month, limitAmount);
    }

    [Fact]
    public async Task Validate_ValidRequest_HasNoErrors()
    {
        var result = await _validator.ValidateAsync(ValidRequest(), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_MissingCategory_ReturnsSingleRequiredError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(categoryId: null), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateBudgetRequest.CategoryId));
        error.ErrorMessage.ShouldBe("La categoría es obligatoria");
    }

    [Fact]
    public async Task Validate_MissingYear_ReturnsSingleRequiredError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(year: null), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateBudgetRequest.Year));
        error.ErrorMessage.ShouldBe("El año es obligatorio");
    }

    [Fact]
    public async Task Validate_MissingMonth_ReturnsSingleRequiredError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(month: null), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateBudgetRequest.Month));
        error.ErrorMessage.ShouldBe("El mes es obligatorio");
    }

    [Fact]
    public async Task Validate_MissingLimit_ReturnsSingleRequiredError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(limitAmount: null), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateBudgetRequest.LimitAmount));
        error.ErrorMessage.ShouldBe("El límite es obligatorio");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(-1)]
    public async Task Validate_MonthOutOfRange_ReturnsRangeError(int month)
    {
        var result = await _validator.ValidateAsync(ValidRequest(month: month), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateBudgetRequest.Month));
        error.ErrorMessage.ShouldBe("El mes debe estar entre 1 y 12");
    }

    [Theory]
    [InlineData(BudgetValidationRules.MinMonth)]
    [InlineData(BudgetValidationRules.MaxMonth)]
    public async Task Validate_MonthAtBoundary_HasNoErrors(int month)
    {
        var result = await _validator.ValidateAsync(ValidRequest(month: month), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2101)]
    public async Task Validate_YearOutOfRange_ReturnsRangeError(int year)
    {
        var result = await _validator.ValidateAsync(ValidRequest(year: year), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateBudgetRequest.Year));
        error.ErrorMessage.ShouldBe("El año debe estar entre 2000 y 2100");
    }

    [Theory]
    [InlineData(BudgetValidationRules.MinYear)]
    [InlineData(BudgetValidationRules.MaxYear)]
    public async Task Validate_YearAtBoundary_HasNoErrors(int year)
    {
        var result = await _validator.ValidateAsync(ValidRequest(year: year), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public async Task Validate_NonPositiveLimit_ReturnsPositiveError(double limit)
    {
        var result = await _validator.ValidateAsync(ValidRequest(limitAmount: (decimal)limit), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateBudgetRequest.LimitAmount));
        error.ErrorMessage.ShouldBe("El límite debe ser mayor que cero");
    }

    [Fact]
    public async Task Validate_MinimumLimit_HasNoErrors()
    {
        var result = await _validator.ValidateAsync(ValidRequest(limitAmount: 0.01m), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_LimitWithMoreThanTwoDecimals_ReturnsPrecisionError()
    {
        var result = await _validator.ValidateAsync(ValidRequest(limitAmount: 1.005m), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateBudgetRequest.LimitAmount));
        error.ErrorMessage.ShouldBe("El límite admite hasta 18 dígitos y 2 decimales");
    }

    [Fact]
    public async Task Validate_LimitWithTrailingZeros_HasNoErrors()
    {
        var result = await _validator.ValidateAsync(ValidRequest(limitAmount: 300.500m), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }
}
