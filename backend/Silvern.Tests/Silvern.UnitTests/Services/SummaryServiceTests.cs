using NSubstitute;
using Shouldly;
using Silvern.Application.DTOs.Request.Summary;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Services;
using Silvern.Application.Validators.Summary;
using Silvern.Domain.Entities;
using Silvern.Domain.Enums;

namespace Silvern.UnitTests.Services;

public class SummaryServiceTests
{
    private const int CurrentUserId = 7;
    private const int Year = 2026;
    private const int Month = 12;
    private const int InvalidMonth = 13;

    private static readonly DateOnly DemoDate = new(Year, Month, 5);

    private readonly IExpenseRepository _expenseRepository = Substitute.For<IExpenseRepository>();
    private readonly IIncomeRepository _incomeRepository = Substitute.For<IIncomeRepository>();
    private readonly IBudgetRepository _budgetRepository = Substitute.For<IBudgetRepository>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();
    private readonly SummaryService _service;

    public SummaryServiceTests()
    {
        _currentUserService.UserId.Returns(CurrentUserId);

        StubPeriod([], []);
        _budgetRepository
            .GetByMonthAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new List<Budget>());

        _service = new SummaryService(
            _expenseRepository,
            _incomeRepository,
            _budgetRepository,
            _currentUserService,
            new MonthlySummaryRequestValidator());
    }

    private void StubPeriod(List<Expense> expenses, List<Income> incomes)
    {
        _expenseRepository
            .GetByPeriodAsync(Arg.Any<int>(), Arg.Any<DateOnly>(), Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .Returns(expenses);
        _incomeRepository
            .GetByPeriodAsync(Arg.Any<int>(), Arg.Any<DateOnly>(), Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .Returns(incomes);
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static Expense CreateExpense(decimal amount)
    {
        return new Expense(amount, DemoDate, null, PaymentMethod.Card, new Category("Comida", CurrentUserId), CurrentUserId);
    }

    private static Category CreateCategory(int id, string name)
    {
        var category = new Category(name, CurrentUserId);
        typeof(Category).GetProperty(nameof(Category.Id))!.SetValue(category, id);

        return category;
    }

    private static Expense CreateExpense(decimal amount, Category category)
    {
        return new Expense(amount, DemoDate, null, PaymentMethod.Card, category, CurrentUserId);
    }

    private static Budget CreateBudget(decimal limit, Category category)
    {
        return new Budget(Year, Month, limit, category, CurrentUserId);
    }

    private void StubBudgets(params Budget[] budgets)
    {
        _budgetRepository
            .GetByMonthAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(budgets.ToList());
    }

    private static Income CreateIncome(decimal amount)
    {
        return new Income(amount, DemoDate, "Salario", null, CurrentUserId);
    }

    [Trait("Case", "CP-RES-01")]
    [Fact]
    public async Task GetMonthlyAsync_WithData_ReturnsExactTotalsAndBalance()
    {
        StubPeriod(
            [CreateExpense(10.10m), CreateExpense(20.20m)],
            [CreateIncome(100.25m), CreateIncome(0.25m)]);

        var response = await _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, Month), Token);

        response.Year.ShouldBe(Year);
        response.Month.ShouldBe(Month);
        response.TotalExpenses.ShouldBe(30.30m);
        response.TotalIncomes.ShouldBe(100.50m);
        response.Balance.ShouldBe(70.20m);
    }

    [Trait("Case", "CP-RES-01")]
    [Fact]
    public async Task GetMonthlyAsync_ExpensesExceedIncomes_ReturnsNegativeBalance()
    {
        StubPeriod([CreateExpense(80.75m)], [CreateIncome(50m)]);

        var response = await _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, Month), Token);

        response.Balance.ShouldBe(-30.75m);
    }

    [Trait("Case", "CP-RES-01")]
    [Fact]
    public async Task GetMonthlyAsync_EmptyMonth_ReturnsZeroTotalsWithTwoDecimals()
    {
        var response = await _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, Month), Token);

        response.TotalExpenses.ShouldBe(0m);
        response.TotalIncomes.ShouldBe(0m);
        response.Balance.ShouldBe(0m);
        response.TotalExpenses.ToString(System.Globalization.CultureInfo.InvariantCulture).ShouldBe("0.00");
    }

    [Trait("Case", "CP-RES-01")]
    [Fact]
    public async Task GetMonthlyAsync_InvalidMonth_ThrowsValidationExceptionWithoutQuerying()
    {
        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, InvalidMonth), Token));

        exception.Errors.ShouldContainKey(nameof(MonthlySummaryRequest.Month));
        await _expenseRepository.DidNotReceive()
            .GetByPeriodAsync(Arg.Any<int>(), Arg.Any<DateOnly>(), Arg.Any<DateOnly>(), Arg.Any<CancellationToken>());
        await _incomeRepository.DidNotReceive()
            .GetByPeriodAsync(Arg.Any<int>(), Arg.Any<DateOnly>(), Arg.Any<DateOnly>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-RES-01")]
    [Theory]
    [InlineData(2026, 12, 31)]
    [InlineData(2026, 2, 28)]
    [InlineData(2028, 2, 29)]
    [InlineData(2026, 4, 30)]
    public async Task GetMonthlyAsync_ValidMonth_QueriesFullMonthRangeForCurrentUser(int year, int month, int lastDay)
    {
        await _service.GetMonthlyAsync(new MonthlySummaryRequest(year, month), Token);

        var from = new DateOnly(year, month, 1);
        var to = new DateOnly(year, month, lastDay);
        await _expenseRepository.Received(1).GetByPeriodAsync(CurrentUserId, from, to, Arg.Any<CancellationToken>());
        await _incomeRepository.Received(1).GetByPeriodAsync(CurrentUserId, from, to, Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-RES-04")]
    [Fact]
    public async Task GetMonthlyAsync_CategoryWithoutBudget_HasNullBudgetAndPercentage()
    {
        var food = CreateCategory(1, "Comida");
        StubPeriod([CreateExpense(10m, food), CreateExpense(5.5m, food)], []);

        var response = await _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, Month), Token);

        var category = response.Categories.ShouldHaveSingleItem();
        category.CategoryId.ShouldBe(1);
        category.CategoryName.ShouldBe("Comida");
        category.Spent.ShouldBe(15.50m);
        category.Budget.ShouldBeNull();
        category.UsedPercentage.ShouldBeNull();
        category.IsOverBudget.ShouldBeFalse();
        response.OverBudgetCategories.ShouldBeEmpty();
    }

    [Trait("Case", "CP-RES-04")]
    [Fact]
    public async Task GetMonthlyAsync_BudgetWithoutExpenses_HasZeroSpent()
    {
        var leisure = CreateCategory(2, "Ocio");
        StubBudgets(CreateBudget(200m, leisure));

        var response = await _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, Month), Token);

        var category = response.Categories.ShouldHaveSingleItem();
        category.CategoryName.ShouldBe("Ocio");
        category.Spent.ShouldBe(0m);
        category.Budget.ShouldBe(200m);
        category.UsedPercentage.ShouldBe(0m);
        category.IsOverBudget.ShouldBeFalse();
    }

    [Trait("Case", "CP-RES-05")]
    [Fact]
    public async Task GetMonthlyAsync_OneThirdUsed_RoundsPercentageToTwoDecimals()
    {
        var food = CreateCategory(1, "Comida");
        StubPeriod([CreateExpense(1m, food)], []);
        StubBudgets(CreateBudget(3m, food));

        var response = await _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, Month), Token);

        response.Categories.ShouldHaveSingleItem().UsedPercentage.ShouldBe(33.33m);
    }

    [Trait("Case", "CP-RES-05")]
    [Fact]
    public async Task GetMonthlyAsync_PercentageMidpoint_RoundsUp()
    {
        var food = CreateCategory(1, "Comida");
        StubPeriod([CreateExpense(1.005m, food)], []);
        StubBudgets(CreateBudget(1m, food));

        var response = await _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, Month), Token);

        response.Categories.ShouldHaveSingleItem().UsedPercentage.ShouldBe(100.50m);
    }

    [Trait("Case", "CP-RES-05")]
    [Fact]
    public async Task GetMonthlyAsync_SpentAboveBudget_MarksAndListsOverBudget()
    {
        var food = CreateCategory(1, "Comida");
        var leisure = CreateCategory(2, "Ocio");
        StubPeriod([CreateExpense(120m, food), CreateExpense(10m, leisure)], []);
        StubBudgets(CreateBudget(100m, food), CreateBudget(50m, leisure));

        var response = await _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, Month), Token);

        var over = response.OverBudgetCategories.ShouldHaveSingleItem();
        over.CategoryName.ShouldBe("Comida");
        over.IsOverBudget.ShouldBeTrue();
        over.UsedPercentage.ShouldBe(120m);
        response.Categories.Single(category => category.CategoryName == "Ocio").IsOverBudget.ShouldBeFalse();
    }

    [Trait("Case", "CP-RES-05")]
    [Fact]
    public async Task GetMonthlyAsync_SpentEqualsBudget_IsNotOverBudget()
    {
        var food = CreateCategory(1, "Comida");
        StubPeriod([CreateExpense(100m, food)], []);
        StubBudgets(CreateBudget(100m, food));

        var response = await _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, Month), Token);

        var category = response.Categories.ShouldHaveSingleItem();
        category.UsedPercentage.ShouldBe(100m);
        category.IsOverBudget.ShouldBeFalse();
        response.OverBudgetCategories.ShouldBeEmpty();
    }

    [Trait("Case", "CP-RES-04")]
    [Fact]
    public async Task GetMonthlyAsync_SeveralCategories_OrdersBySpentDescendingThenName()
    {
        var food = CreateCategory(1, "Comida");
        var transport = CreateCategory(2, "Transporte");
        var leisure = CreateCategory(3, "Ocio");
        var health = CreateCategory(4, "Salud");
        StubPeriod(
            [CreateExpense(50m, transport), CreateExpense(50m, food), CreateExpense(80m, health)],
            []);
        StubBudgets(CreateBudget(10m, leisure));

        var response = await _service.GetMonthlyAsync(new MonthlySummaryRequest(Year, Month), Token);

        response.Categories.Select(category => category.CategoryName)
            .ShouldBe(["Salud", "Comida", "Transporte", "Ocio"]);
    }
}
