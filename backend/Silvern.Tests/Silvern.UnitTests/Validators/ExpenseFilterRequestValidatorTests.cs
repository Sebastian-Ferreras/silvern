using Shouldly;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Expenses;
using Silvern.Application.Validators.Expenses;
using Silvern.Domain.Enums;

namespace Silvern.UnitTests.Validators;

public class ExpenseFilterRequestValidatorTests
{
    private readonly ExpenseFilterRequestValidator _validator = new();

    [Fact]
    public async Task Validate_Defaults_HasNoErrors()
    {
        var result = await _validator.ValidateAsync(new ExpenseFilterRequest(), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_AllFiltersSet_HasNoErrors()
    {
        var request = new ExpenseFilterRequest
        {
            From = new DateOnly(2026, 12, 1),
            To = new DateOnly(2026, 12, 31),
            CategoryId = 1,
            PaymentMethod = PaymentMethod.Card
        };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_FromAfterTo_ReturnsError()
    {
        var request = new ExpenseFilterRequest { From = new DateOnly(2026, 12, 2), To = new DateOnly(2026, 12, 1) };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(ExpenseFilterRequest.From));
        error.ErrorMessage.ShouldBe("La fecha inicial no puede ser posterior a la fecha final");
    }

    [Fact]
    public async Task Validate_FromEqualToTo_HasNoErrors()
    {
        var date = new DateOnly(2026, 12, 1);
        var request = new ExpenseFilterRequest { From = date, To = date };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Validate_OnlyOneDateSet_HasNoErrors(bool onlyFrom)
    {
        var date = new DateOnly(2026, 12, 1);
        var request = onlyFrom ? new ExpenseFilterRequest { From = date } : new ExpenseFilterRequest { To = date };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validate_PageZero_ReturnsError()
    {
        var request = new ExpenseFilterRequest { Page = 0 };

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
        var request = new ExpenseFilterRequest { PageSize = pageSize };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(PaginationParams.PageSize));
        error.ErrorMessage.ShouldBe("El tamaño de página debe estar entre 1 y 100");
    }

    [Fact]
    public async Task Validate_PaymentMethodOutsideEnum_ReturnsError()
    {
        var request = new ExpenseFilterRequest { PaymentMethod = (PaymentMethod)99 };

        var result = await _validator.ValidateAsync(request, TestContext.Current.CancellationToken);

        var error = result.Errors.ShouldHaveSingleItem();
        error.PropertyName.ShouldBe(nameof(ExpenseFilterRequest.PaymentMethod));
        error.ErrorMessage.ShouldBe("El método de pago no es válido");
    }
}
