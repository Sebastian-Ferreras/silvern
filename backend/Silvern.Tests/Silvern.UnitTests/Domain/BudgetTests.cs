using Shouldly;
using Silvern.Domain.Entities;
using Silvern.Domain.Exceptions;

namespace Silvern.UnitTests.Domain;

public class BudgetTests
{
    private const int ValidUserId = 1;
    private const int OtherUserId = 2;
    private const int ValidYear = 2026;
    private const int ValidMonth = 12;
    private const decimal ValidLimit = 300.5m;

    private static Category CreateCategory(int userId = ValidUserId)
    {
        return new Category("Comida", userId);
    }

    private static Budget CreateBudget(Category? category = null)
    {
        return new Budget(ValidYear, ValidMonth, ValidLimit, category ?? CreateCategory(), ValidUserId);
    }

    [Fact]
    public void Constructor_ValidData_CreatesBudget()
    {
        var category = CreateCategory();

        var budget = new Budget(ValidYear, ValidMonth, ValidLimit, category, ValidUserId);

        budget.Year.ShouldBe(ValidYear);
        budget.Month.ShouldBe(ValidMonth);
        budget.LimitAmount.ShouldBe(ValidLimit);
        budget.Category.ShouldBeSameAs(category);
        budget.CategoryId.ShouldBe(category.Id);
        budget.UserId.ShouldBe(ValidUserId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(-1)]
    public void Constructor_MonthOutOfRange_ThrowsBusinessRuleException(int month)
    {
        Should.Throw<BusinessRuleException>(() =>
            new Budget(ValidYear, month, ValidLimit, CreateCategory(), ValidUserId));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(12)]
    public void Constructor_MonthAtBoundary_CreatesBudget(int month)
    {
        var budget = new Budget(ValidYear, month, ValidLimit, CreateCategory(), ValidUserId);

        budget.Month.ShouldBe(month);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void Constructor_NonPositiveLimit_ThrowsBusinessRuleException(double limit)
    {
        Should.Throw<BusinessRuleException>(() =>
            new Budget(ValidYear, ValidMonth, (decimal)limit, CreateCategory(), ValidUserId));
    }

    [Fact]
    public void Constructor_MinimumLimit_CreatesBudget()
    {
        var budget = new Budget(ValidYear, ValidMonth, 0.01m, CreateCategory(), ValidUserId);

        budget.LimitAmount.ShouldBe(0.01m);
    }

    [Fact]
    public void Constructor_CategoryOfAnotherUser_ThrowsBusinessRuleException()
    {
        var foreignCategory = CreateCategory(OtherUserId);

        Should.Throw<BusinessRuleException>(() =>
            new Budget(ValidYear, ValidMonth, ValidLimit, foreignCategory, ValidUserId));
    }

    [Fact]
    public void Update_ValidData_ReplacesAllFields()
    {
        var budget = CreateBudget();
        var newCategory = new Category("Transporte", ValidUserId);

        budget.Update(2027, 1, 200m, newCategory);

        budget.Year.ShouldBe(2027);
        budget.Month.ShouldBe(1);
        budget.LimitAmount.ShouldBe(200m);
        budget.Category.ShouldBeSameAs(newCategory);
        budget.UserId.ShouldBe(ValidUserId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Update_MonthOutOfRange_ThrowsBusinessRuleException(int month)
    {
        var budget = CreateBudget();

        Should.Throw<BusinessRuleException>(() =>
            budget.Update(ValidYear, month, ValidLimit, CreateCategory()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Update_NonPositiveLimit_ThrowsBusinessRuleException(double limit)
    {
        var budget = CreateBudget();

        Should.Throw<BusinessRuleException>(() =>
            budget.Update(ValidYear, ValidMonth, (decimal)limit, CreateCategory()));
    }

    [Fact]
    public void Update_CategoryOfAnotherUser_ThrowsBusinessRuleException()
    {
        var budget = CreateBudget();

        Should.Throw<BusinessRuleException>(() =>
            budget.Update(ValidYear, ValidMonth, ValidLimit, CreateCategory(OtherUserId)));
    }
}
