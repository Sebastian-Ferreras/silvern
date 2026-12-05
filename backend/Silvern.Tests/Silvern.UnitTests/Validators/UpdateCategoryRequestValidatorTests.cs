using Shouldly;
using Silvern.Application.DTOs.Request.Categories;
using Silvern.Application.Validators.Categories;

namespace Silvern.UnitTests.Validators;

public class UpdateCategoryRequestValidatorTests
{
    private readonly UpdateCategoryRequestValidator _validator = new();

    [Theory]
    [InlineData(1)]
    [InlineData(CategoryValidationRules.NameMaxLength)]
    public async Task Validate_NameWithinLimits_HasNoErrors(int length)
    {
        var request = new UpdateCategoryRequest(new string('a', length));

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_EmptyName_ReturnsSingleRequiredError(string? name)
    {
        var request = new UpdateCategoryRequest(name);

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateCategoryRequest.Name));
        error.ErrorMessage.ShouldBe("El nombre es obligatorio");
    }

    [Fact]
    public async Task Validate_NameTooLong_ReturnsLengthError()
    {
        var request = new UpdateCategoryRequest(new string('a', CategoryValidationRules.NameMaxLength + 1));

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(UpdateCategoryRequest.Name));
        error.ErrorMessage.ShouldBe("El nombre no puede superar los 50 caracteres");
    }
}
