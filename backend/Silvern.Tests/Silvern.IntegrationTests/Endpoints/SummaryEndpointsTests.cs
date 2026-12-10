using System.Net;
using System.Text.Json;
using Shouldly;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class SummaryEndpointsTests
{
    private const int Year = 2026;
    private const int Month = 11;
    private const decimal FirstExpense = 40.25m;
    private const decimal SecondExpense = 60.25m;
    private const decimal DemoIncome = 300m;
    private const decimal ExceededLimit = 50m;
    private const decimal UnusedLimit = 80m;
    private const decimal EdgeAmount = 10m;
    private const decimal OutsideAmount = 999m;

    private static readonly DateOnly FirstDay = new(Year, Month, 1);
    private static readonly DateOnly LastDay = new(Year, Month, 30);
    private static readonly DateOnly DayBefore = new(Year, Month - 1, 31);
    private static readonly DateOnly DayAfter = new(Year, Month + 1, 1);

    private static string SummaryUrl(int year, int month) => $"/api/summary/{year}/{month}";

    [Trait("Case", "CP-RES-01")]
    [Fact]
    public async Task GetMonthly_MonthWithData_ReturnsExactTotalsAndBalance()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        await client.CreateExpenseAsync(token, category.Id, FirstExpense, FirstDay);
        await client.CreateExpenseAsync(token, category.Id, SecondExpense, LastDay);
        await client.CreateIncomeAsync(token, DemoIncome, FirstDay);

        var response = await client.GetWithTokenAsync(SummaryUrl(Year, Month), token);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.ReadJsonAsync();
        body.GetProperty("year").GetInt32().ShouldBe(Year);
        body.GetProperty("month").GetInt32().ShouldBe(Month);
        body.GetProperty("totalExpenses").GetRawText().ShouldBe("100.50");
        body.GetProperty("totalIncomes").GetRawText().ShouldBe("300.00");
        body.GetProperty("balance").GetRawText().ShouldBe("199.50");
    }

    [Trait("Case", "CP-RES-01")]
    [Fact]
    public async Task GetMonthly_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(SummaryUrl(Year, Month), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-RES-02")]
    [Fact]
    public async Task GetMonthly_EmptyMonth_ReturnsZerosAndEmptyLists()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync(SummaryUrl(Year, Month), token);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.ReadJsonAsync();
        body.GetProperty("totalExpenses").GetRawText().ShouldBe("0.00");
        body.GetProperty("totalIncomes").GetRawText().ShouldBe("0.00");
        body.GetProperty("balance").GetRawText().ShouldBe("0.00");
        body.GetProperty("categories").GetArrayLength().ShouldBe(0);
        body.GetProperty("overBudgetCategories").GetArrayLength().ShouldBe(0);
    }

    [Trait("Case", "CP-RES-03")]
    [Fact]
    public async Task GetMonthly_MovementsOutsideTheMonth_AreNotCounted()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        await client.CreateExpenseAsync(token, category.Id, OutsideAmount, DayBefore);
        await client.CreateExpenseAsync(token, category.Id, OutsideAmount, DayAfter);
        await client.CreateExpenseAsync(token, category.Id, EdgeAmount, FirstDay);
        await client.CreateExpenseAsync(token, category.Id, EdgeAmount, LastDay);
        await client.CreateIncomeAsync(token, OutsideAmount, DayBefore);
        await client.CreateIncomeAsync(token, OutsideAmount, DayAfter);
        await client.CreateIncomeAsync(token, EdgeAmount, FirstDay);
        await client.CreateIncomeAsync(token, EdgeAmount, LastDay);

        var response = await client.GetWithTokenAsync(SummaryUrl(Year, Month), token);

        var body = await response.ReadJsonAsync();
        body.GetProperty("totalExpenses").GetRawText().ShouldBe("20.00");
        body.GetProperty("totalIncomes").GetRawText().ShouldBe("20.00");
        body.GetProperty("balance").GetRawText().ShouldBe("0.00");
    }

    [Trait("Case", "CP-RES-05")]
    [Fact]
    public async Task GetMonthly_SpentOverBudget_MarksCategoryAndListsIt()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        await client.CreateBudgetAsync(token, category.Id, Year, Month, ExceededLimit);
        await client.CreateExpenseAsync(token, category.Id, SecondExpense, FirstDay);

        var response = await client.GetWithTokenAsync(SummaryUrl(Year, Month), token);

        var body = await response.ReadJsonAsync();
        var entry = body.GetProperty("categories").EnumerateArray().Single();
        entry.GetProperty("categoryId").GetInt32().ShouldBe(category.Id);
        entry.GetProperty("categoryName").GetString().ShouldBe(category.Name);
        entry.GetProperty("spent").GetRawText().ShouldBe("60.25");
        entry.GetProperty("budget").GetRawText().ShouldBe("50.00");
        entry.GetProperty("usedPercentage").GetDecimal().ShouldBe(120.5m);
        entry.GetProperty("isOverBudget").GetBoolean().ShouldBeTrue();
        var overBudget = body.GetProperty("overBudgetCategories").EnumerateArray().Single();
        overBudget.GetProperty("categoryId").GetInt32().ShouldBe(category.Id);
    }

    [Trait("Case", "CP-RES-06")]
    [Fact]
    public async Task GetMonthly_BudgetWithoutExpenses_ReturnsZeroSpent()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        await client.CreateBudgetAsync(token, category.Id, Year, Month, UnusedLimit);

        var response = await client.GetWithTokenAsync(SummaryUrl(Year, Month), token);

        var body = await response.ReadJsonAsync();
        var entry = body.GetProperty("categories").EnumerateArray().Single();
        entry.GetProperty("spent").GetRawText().ShouldBe("0.00");
        entry.GetProperty("budget").GetRawText().ShouldBe("80.00");
        entry.GetProperty("usedPercentage").GetDecimal().ShouldBe(0m);
        entry.GetProperty("isOverBudget").GetBoolean().ShouldBeFalse();
        body.GetProperty("overBudgetCategories").GetArrayLength().ShouldBe(0);
    }

    [Trait("Case", "CP-RES-07")]
    [Theory]
    [InlineData(Year, 13)]
    [InlineData(Year, 0)]
    [InlineData(1999, Month)]
    [InlineData(2101, Month)]
    public async Task GetMonthly_InvalidYearOrMonth_ReturnsBadRequest(int year, int month)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync(SummaryUrl(year, month), token);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Trait("Case", "CP-RES-08")]
    [Fact]
    public async Task GetMonthly_DataOfAnotherUser_DoesNotChangeTheSummary()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var tokenA = await client.RegisterAndGetTokenAsync();
        var tokenB = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var categoryA = await client.CreateCategoryAsync(tokenA);
        var categoryB = await client.CreateCategoryAsync(tokenB);
        await client.CreateExpenseAsync(tokenA, categoryA.Id, FirstExpense, FirstDay);
        await client.CreateExpenseAsync(tokenB, categoryB.Id, OutsideAmount, FirstDay);
        await client.CreateIncomeAsync(tokenB, OutsideAmount, FirstDay);
        await client.CreateBudgetAsync(tokenB, categoryB.Id, Year, Month, ExceededLimit);

        var response = await client.GetWithTokenAsync(SummaryUrl(Year, Month), tokenA);

        var body = await response.ReadJsonAsync();
        body.GetProperty("totalExpenses").GetRawText().ShouldBe("40.25");
        body.GetProperty("totalIncomes").GetRawText().ShouldBe("0.00");
        body.GetProperty("balance").GetRawText().ShouldBe("-40.25");
        body.GetProperty("categories").EnumerateArray()
            .Select(category => category.GetProperty("categoryId").GetInt32())
            .ShouldBe([categoryA.Id]);
        body.GetProperty("overBudgetCategories").ValueKind.ShouldBe(JsonValueKind.Array);
        body.GetProperty("overBudgetCategories").GetArrayLength().ShouldBe(0);
    }
}
