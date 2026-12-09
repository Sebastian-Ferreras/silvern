using Shouldly;
using Silvern.Application.DTOs.Request.Summary;
using Silvern.Application.Validators.Summary;

namespace Silvern.UnitTests.Validators;

public class MonthlySummaryRequestValidatorTests
{
    private readonly MonthlySummaryRequestValidator _validator = new();

    [Theory]
    [InlineData(2000, 1)]
    [InlineData(2026, 12)]
    [InlineData(2100, 6)]
    public async Task Validate_YearAndMonthInRange_HasNoErrors(int year, int month)
    {
        var result = await _validator.ValidateAsync(new MonthlySummaryRequest(year, month), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public async Task Validate_MonthOutOfRange_ReturnsError(int month)
    {
        var result = await _validator.ValidateAsync(new MonthlySummaryRequest(2026, month), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(MonthlySummaryRequest.Month));
        error.ErrorMessage.ShouldBe("El mes debe estar entre 1 y 12");
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2101)]
    public async Task Validate_YearOutOfRange_ReturnsError(int year)
    {
        var result = await _validator.ValidateAsync(new MonthlySummaryRequest(year, 6), TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(MonthlySummaryRequest.Year));
        error.ErrorMessage.ShouldBe("El año debe estar entre 2000 y 2100");
    }
}
