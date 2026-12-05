using Shouldly;
using Silvern.Domain.Entities;
using Silvern.Domain.Enums;
using Silvern.Domain.Exceptions;

namespace Silvern.UnitTests.Domain;

public class ExpenseTests
{
    private const int ValidUserId = 1;
    private const int OtherUserId = 2;
    private const decimal ValidAmount = 12.5m;
    private static readonly DateOnly ValidDate = new(2026, 12, 5);

    private static Category CreateCategory(int userId = ValidUserId)
    {
        return new Category("Comida", userId);
    }

    private static Expense CreateExpense(Category? category = null)
    {
        return new Expense(
            ValidAmount,
            ValidDate,
            "Almuerzo",
            PaymentMethod.Card,
            category ?? CreateCategory(),
            ValidUserId);
    }

    [Fact]
    public void Constructor_ValidData_CreatesExpense()
    {
        var category = CreateCategory();

        var expense = new Expense(ValidAmount, ValidDate, "Almuerzo", PaymentMethod.Card, category, ValidUserId);

        expense.Amount.ShouldBe(ValidAmount);
        expense.Date.ShouldBe(ValidDate);
        expense.Description.ShouldBe("Almuerzo");
        expense.PaymentMethod.ShouldBe(PaymentMethod.Card);
        expense.Category.ShouldBeSameAs(category);
        expense.CategoryId.ShouldBe(category.Id);
        expense.UserId.ShouldBe(ValidUserId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void Constructor_NonPositiveAmount_ThrowsBusinessRuleException(double amount)
    {
        Should.Throw<BusinessRuleException>(() =>
            new Expense((decimal)amount, ValidDate, null, PaymentMethod.Cash, CreateCategory(), ValidUserId));
    }

    [Fact]
    public void Constructor_MinimumAmount_CreatesExpense()
    {
        var expense = new Expense(0.01m, ValidDate, null, PaymentMethod.Cash, CreateCategory(), ValidUserId);

        expense.Amount.ShouldBe(0.01m);
    }

    [Fact]
    public void Constructor_PaymentMethodOutsideEnum_ThrowsBusinessRuleException()
    {
        Should.Throw<BusinessRuleException>(() =>
            new Expense(ValidAmount, ValidDate, null, (PaymentMethod)99, CreateCategory(), ValidUserId));
    }

    [Fact]
    public void Constructor_CategoryOfAnotherUser_ThrowsBusinessRuleException()
    {
        var foreignCategory = CreateCategory(OtherUserId);

        Should.Throw<BusinessRuleException>(() =>
            new Expense(ValidAmount, ValidDate, null, PaymentMethod.Cash, foreignCategory, ValidUserId));
    }

    [Fact]
    public void Constructor_DescriptionWithSurroundingSpaces_TrimsDescription()
    {
        var expense = new Expense(ValidAmount, ValidDate, "  Almuerzo  ", PaymentMethod.Cash, CreateCategory(), ValidUserId);

        expense.Description.ShouldBe("Almuerzo");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_EmptyDescription_StoresNull(string? description)
    {
        var expense = new Expense(ValidAmount, ValidDate, description, PaymentMethod.Cash, CreateCategory(), ValidUserId);

        expense.Description.ShouldBeNull();
    }

    [Fact]
    public void Update_ValidData_ReplacesAllFields()
    {
        var expense = CreateExpense();
        var newCategory = new Category("Transporte", ValidUserId);
        var newDate = new DateOnly(2026, 12, 6);

        expense.Update(30m, newDate, "  Taxi  ", PaymentMethod.Transfer, newCategory);

        expense.Amount.ShouldBe(30m);
        expense.Date.ShouldBe(newDate);
        expense.Description.ShouldBe("Taxi");
        expense.PaymentMethod.ShouldBe(PaymentMethod.Transfer);
        expense.Category.ShouldBeSameAs(newCategory);
        expense.UserId.ShouldBe(ValidUserId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Update_NonPositiveAmount_ThrowsBusinessRuleException(double amount)
    {
        var expense = CreateExpense();

        Should.Throw<BusinessRuleException>(() =>
            expense.Update((decimal)amount, ValidDate, null, PaymentMethod.Cash, CreateCategory()));
    }

    [Fact]
    public void Update_PaymentMethodOutsideEnum_ThrowsBusinessRuleException()
    {
        var expense = CreateExpense();

        Should.Throw<BusinessRuleException>(() =>
            expense.Update(ValidAmount, ValidDate, null, (PaymentMethod)99, CreateCategory()));
    }

    [Fact]
    public void Update_CategoryOfAnotherUser_ThrowsBusinessRuleException()
    {
        var expense = CreateExpense();

        Should.Throw<BusinessRuleException>(() =>
            expense.Update(ValidAmount, ValidDate, null, PaymentMethod.Cash, CreateCategory(OtherUserId)));
    }

    [Fact]
    public void Update_EmptyDescription_StoresNull()
    {
        var expense = CreateExpense();

        expense.Update(ValidAmount, ValidDate, "   ", PaymentMethod.Cash, CreateCategory());

        expense.Description.ShouldBeNull();
    }
}
