using Shouldly;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Budgets;
using Silvern.Application.Validators.Budgets;

namespace Silvern.UnitTests.Validators;

public class BudgetFilterRequestValidatorTests
{
    private readonly BudgetFilterRequestValidator _validator = new();

    [Fact]
    public async Task Validate_Defaults_HasNoErrors()
    {
        var result = await _validator.ValidateAsync(new BudgetFilterRequest(), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_YearAndMonthSet_HasNoErrors()
    {
        var request = new BudgetFilterRequest { Year = 2026, Month = 12 };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Validate_OnlyOneOfYearOrMonthSet_HasNoErrors(bool onlyYear)
    {
        var request = onlyYear ? new BudgetFilterRequest { Year = 2026 } : new BudgetFilterRequest { Month = 12 };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public async Task Validate_MonthOutOfRange_ReturnsError(int month)
    {
        var request = new BudgetFilterRequest { Month = month };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(BudgetFilterRequest.Month));
        error.ErrorMessage.ShouldBe("El mes debe estar entre 1 y 12");
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2101)]
    public async Task Validate_YearOutOfRange_ReturnsError(int year)
    {
        var request = new BudgetFilterRequest { Year = year };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(BudgetFilterRequest.Year));
        error.ErrorMessage.ShouldBe("El año debe estar entre 2000 y 2100");
    }

    [Theory]
    [InlineData(2000)]
    [InlineData(2100)]
    public async Task Validate_YearAtLimits_HasNoErrors(int year)
    {
        var request = new BudgetFilterRequest { Year = year };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_PageZero_ReturnsError()
    {
        var request = new BudgetFilterRequest { Page = 0 };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(PaginationParams.Page));
        error.ErrorMessage.ShouldBe("La página debe ser mayor o igual a 1");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task Validate_PageSizeOutOfRange_ReturnsError(int pageSize)
    {
        var request = new BudgetFilterRequest { PageSize = pageSize };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(PaginationParams.PageSize));
        error.ErrorMessage.ShouldBe("El tamaño de página debe estar entre 1 y 100");
    }
}
