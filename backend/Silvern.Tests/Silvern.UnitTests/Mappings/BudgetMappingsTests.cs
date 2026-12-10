using System.Globalization;
using Shouldly;
using Silvern.Application.Mappings;
using Silvern.Domain.Entities;

namespace Silvern.UnitTests.Mappings;

public class BudgetMappingsTests
{
    private const int UserId = 1;
    private const int Year = 2026;
    private const int Month = 12;

    private static Budget CreateBudget(decimal limitAmount)
    {
        var category = new Category("Comida", UserId);

        return new Budget(Year, Month, limitAmount, category, UserId);
    }

    [Theory]
    [InlineData(300.5, "300.50")]
    [InlineData(300, "300.00")]
    [InlineData(0.01, "0.01")]
    public void ToResponse_LimitAmount_UsesTwoDecimals(double limitAmount, string expected)
    {
        var budget = CreateBudget((decimal)limitAmount);

        var response = budget.ToResponse();

        response.LimitAmount.ToString(CultureInfo.InvariantCulture).ShouldBe(expected);
    }

    [Fact]
    public void ToResponse_ValidBudget_CopiesAllFields()
    {
        var budget = CreateBudget(300.5m);

        var response = budget.ToResponse();

        response.Id.ShouldBe(budget.Id);
        response.Year.ShouldBe(Year);
        response.Month.ShouldBe(Month);
        response.CategoryId.ShouldBe(budget.CategoryId);
        response.CategoryName.ShouldBe("Comida");
    }
}
