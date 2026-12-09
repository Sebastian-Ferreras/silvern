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
}
