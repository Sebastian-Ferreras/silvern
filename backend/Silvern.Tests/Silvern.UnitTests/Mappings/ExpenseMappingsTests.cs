using System.Globalization;
using Shouldly;
using Silvern.Application.Mappings;
using Silvern.Domain.Entities;
using Silvern.Domain.Enums;

namespace Silvern.UnitTests.Mappings;

public class ExpenseMappingsTests
{
    private const int UserId = 1;
    private static readonly DateOnly ValidDate = new(2026, 12, 5);

    private static Expense CreateExpense(decimal amount, string? description = "Almuerzo")
    {
        var category = new Category("Comida", UserId);

        return new Expense(amount, ValidDate, description, PaymentMethod.Card, category, UserId);
    }

    [Theory]
    [InlineData(12.5, "12.50")]
    [InlineData(12, "12.00")]
    [InlineData(0.01, "0.01")]
    public void ToResponse_Amount_UsesTwoDecimals(double amount, string expected)
    {
        var expense = CreateExpense((decimal)amount);

        var response = expense.ToResponse();

        response.Amount.ToString(CultureInfo.InvariantCulture).ShouldBe(expected);
    }

    [Fact]
    public void ToResponse_ValidExpense_CopiesAllFields()
    {
        var expense = CreateExpense(12.5m);

        var response = expense.ToResponse();

        response.Id.ShouldBe(expense.Id);
        response.Date.ShouldBe(ValidDate);
        response.Description.ShouldBe("Almuerzo");
        response.CategoryId.ShouldBe(expense.CategoryId);
        response.CategoryName.ShouldBe("Comida");
        response.PaymentMethod.ShouldBe(PaymentMethod.Card);
    }

    [Fact]
    public void ToResponse_NoDescription_KeepsNull()
    {
        var expense = CreateExpense(12.5m, description: null);

        var response = expense.ToResponse();

        response.Description.ShouldBeNull();
    }

    [Theory]
    [InlineData(12.5, "12.50")]
    [InlineData(12, "12.00")]
    public void ToMoney_Amount_ForcesScaleTwo(double amount, string expected)
    {
        var money = ((decimal)amount).ToMoney();

        money.ToString(CultureInfo.InvariantCulture).ShouldBe(expected);
    }
}
