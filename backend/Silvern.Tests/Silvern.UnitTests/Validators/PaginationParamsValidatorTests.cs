using Shouldly;
using Silvern.Application.DTOs.Common;
using Silvern.Application.Validators.Common;

namespace Silvern.UnitTests.Validators;

public class PaginationParamsValidatorTests
{
    private readonly PaginationParamsValidator _validator = new();

    [Fact]
    public async Task Validate_Defaults_HasNoErrors()
    {
        var result = await _validator.ValidateAsync(new PaginationParams(), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(5, 100)]
    public async Task Validate_BoundaryValues_HasNoErrors(int page, int pageSize)
    {
        var request = new PaginationParams { Page = page, PageSize = pageSize };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Validate_PageBelowOne_ReturnsError(int page)
    {
        var request = new PaginationParams { Page = page };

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
        var request = new PaginationParams { PageSize = pageSize };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(PaginationParams.PageSize));
        error.ErrorMessage.ShouldBe("El tamaño de página debe estar entre 1 y 100");
    }

    [Theory]
    [InlineData(0, 20, 0)]
    [InlineData(1, 20, 1)]
    [InlineData(20, 20, 1)]
    [InlineData(21, 20, 2)]
    [InlineData(5, 2, 3)]
    public void TotalPages_VariousCounts_RoundsUp(int totalCount, int pageSize, int expected)
    {
        var response = new PagedResponse<int>([], 1, pageSize, totalCount);

        response.TotalPages.ShouldBe(expected);
    }
}
