using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Response.Budgets;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class BudgetsEndpointsTests
{
    private const string InvalidCategoryMessage = "La categoría no es válida";
    private const string DuplicateMessage = "Ya existe un presupuesto para esa categoría en ese mes";
    private const decimal SmallestLimit = 0.01m;
    private const decimal UpdatedLimit = 200m;
    private const int MonthsPerYear = 12;
    private const int FirstYear = 2020;

    [Trait("Case", "CP-PRE-01")]
    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedWithCategoryNameAndTwoDecimals()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Post, BudgetTestHelper.BudgetsUrl, token, BudgetTestHelper.BudgetBody(category.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var body = await response.ReadJsonAsync();
        body.GetProperty("limitAmount").GetRawText().ShouldBe("300.50");
        body.GetProperty("year").GetInt32().ShouldBe(BudgetTestHelper.DemoYear);
        body.GetProperty("month").GetInt32().ShouldBe(BudgetTestHelper.DemoMonth);
        body.GetProperty("categoryId").GetInt32().ShouldBe(category.Id);
        body.GetProperty("categoryName").GetString().ShouldBe(category.Name);
        var id = body.GetProperty("id").GetInt32();
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.AbsolutePath.ShouldBe(BudgetTestHelper.BudgetUrl(id));
    }

    [Trait("Case", "CP-PRE-03")]
    [Fact]
    public async Task Create_SmallestLimit_ReturnsCreated()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Post, BudgetTestHelper.BudgetsUrl, token, BudgetTestHelper.BudgetBody(category.Id, limitAmount: SmallestLimit));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Trait("Case", "CP-PRE-01")]
    [Fact]
    public async Task Create_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(BudgetTestHelper.BudgetsUrl, BudgetTestHelper.BudgetBody(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-PRE-02")]
    [Fact]
    public async Task Create_SameCategoryYearAndMonth_ReturnsConflict()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        await client.CreateBudgetAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(HttpMethod.Post, BudgetTestHelper.BudgetsUrl, token, BudgetTestHelper.BudgetBody(category.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await response.ReadJsonAsync()).GetProperty("detail").GetString().ShouldBe(DuplicateMessage);
    }

    [Trait("Case", "CP-PRE-02")]
    [Fact]
    public async Task Create_SameCategoryInAnotherMonth_ReturnsCreated()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        await client.CreateBudgetAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Post, BudgetTestHelper.BudgetsUrl, token, BudgetTestHelper.BudgetBody(category.Id, month: BudgetTestHelper.DemoMonth - 1));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Trait("Case", "CP-PRE-03")]
    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public async Task Create_MonthOutOfRange_ReturnsBadRequestOnMonth(int month)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Post, BudgetTestHelper.BudgetsUrl, token, BudgetTestHelper.BudgetBody(category.Id, month: month));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty("Month", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-PRE-03")]
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Create_NonPositiveLimit_ReturnsBadRequestOnLimitAmount(int limit)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Post, BudgetTestHelper.BudgetsUrl, token, BudgetTestHelper.BudgetBody(category.Id, limitAmount: limit));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty("LimitAmount", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-PRE-03")]
    [Fact]
    public async Task Create_MissingCategory_ReturnsBadRequestOnCategoryId()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Post, BudgetTestHelper.BudgetsUrl, token, BudgetTestHelper.BudgetBody(null));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty("CategoryId", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task Create_CategoryOfAnotherUser_ReturnsSameErrorAsUnknownCategory()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var othersCategory = await client.CreateCategoryAsync(otherToken);

        var response = await client.SendWithTokenAsync(HttpMethod.Post, BudgetTestHelper.BudgetsUrl, token, BudgetTestHelper.BudgetBody(othersCategory.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.GetProperty("CategoryId").EnumerateArray().Select(message => message.GetString()).ShouldBe([InvalidCategoryMessage]);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task GetById_OwnBudget_ReturnsOk()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateBudgetAsync(token, category.Id);

        var response = await client.GetWithTokenAsync(BudgetTestHelper.BudgetUrl(created.Id), token);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var budget = await response.Content.ReadFromJsonAsync<BudgetResponse>(BudgetTestHelper.JsonOptions, TestContext.Current.CancellationToken);
        budget.ShouldBe(created);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync(BudgetTestHelper.BudgetUrl(int.MaxValue), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task GetById_BudgetOfAnotherUser_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateBudgetAsync(token, category.Id);

        var response = await client.GetWithTokenAsync(BudgetTestHelper.BudgetUrl(created.Id), otherToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task GetById_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(BudgetTestHelper.BudgetUrl(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-PRE-04")]
    [Fact]
    public async Task GetPaged_YearAndMonth_ReturnsOnlyThatMonthWithCategoryName()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var food = await client.CreateCategoryAsync(token, "Comida");
        var transport = await client.CreateCategoryAsync(token, "Transporte");
        var foodBudget = await client.CreateBudgetAsync(token, food.Id);
        var transportBudget = await client.CreateBudgetAsync(token, transport.Id);
        await client.CreateBudgetAsync(token, food.Id, month: BudgetTestHelper.DemoMonth - 1);
        await client.CreateBudgetAsync(token, food.Id, year: BudgetTestHelper.DemoYear - 1);

        var page = await client.GetBudgetsPageAsync(token, $"?year={BudgetTestHelper.DemoYear}&month={BudgetTestHelper.DemoMonth}");

        page.Items.Select(budget => budget.Id).ShouldBe([foodBudget.Id, transportBudget.Id]);
        page.Items.Select(budget => budget.CategoryName).ShouldBe([food.Name, transport.Name]);
        page.TotalCount.ShouldBe(2);
    }

    [Trait("Case", "CP-PRE-04")]
    [Fact]
    public async Task GetPaged_OnlyYear_ReturnsEveryMonthOfThatYearNewestFirst()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var december = await client.CreateBudgetAsync(token, category.Id);
        var november = await client.CreateBudgetAsync(token, category.Id, month: BudgetTestHelper.DemoMonth - 1);
        await client.CreateBudgetAsync(token, category.Id, year: BudgetTestHelper.DemoYear - 1);

        var page = await client.GetBudgetsPageAsync(token, $"?year={BudgetTestHelper.DemoYear}");

        page.Items.Select(budget => budget.Id).ShouldBe([december.Id, november.Id]);
        page.TotalCount.ShouldBe(2);
    }

    [Trait("Case", "CP-PRE-04")]
    [Fact]
    public async Task GetPaged_WithoutQuery_ReturnsFirstPageWithDefaultsAndTotals()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        const int budgetCount = 21;
        for (var index = 0; index < budgetCount; index++)
        {
            await client.CreateBudgetAsync(token, category.Id, FirstYear + index / MonthsPerYear, index % MonthsPerYear + 1);
        }

        var page = await client.GetBudgetsPageAsync(token);

        page.Page.ShouldBe(PaginationParams.DefaultPage);
        page.PageSize.ShouldBe(PaginationParams.DefaultPageSize);
        page.Items.Count.ShouldBe(PaginationParams.DefaultPageSize);
        page.TotalCount.ShouldBe(budgetCount);
        page.TotalPages.ShouldBe(2);
    }

    [Trait("Case", "CP-PRE-04")]
    [Theory]
    [InlineData("month=0", "Month")]
    [InlineData("month=13", "Month")]
    [InlineData("year=1999", "Year")]
    [InlineData("pageSize=101", "PageSize")]
    [InlineData("pageSize=0", "PageSize")]
    [InlineData("page=0", "Page")]
    public async Task GetPaged_InvalidQuery_ReturnsBadRequestWithErrors(string query, string expectedField)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync($"{BudgetTestHelper.BudgetsUrl}?{query}", token);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty(expectedField, out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task GetPaged_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(BudgetTestHelper.BudgetsUrl, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task GetPaged_TwoUsers_ReturnsOnlyOwnBudgets()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await client.CreateCategoryAsync(token);
        var otherCategory = await client.CreateCategoryAsync(otherToken);
        var own = await client.CreateBudgetAsync(token, category.Id);
        await client.CreateBudgetAsync(otherToken, otherCategory.Id);

        var page = await client.GetBudgetsPageAsync(token);

        page.Items.Select(budget => budget.Id).ShouldBe([own.Id]);
        page.TotalCount.ShouldBe(1);
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task Update_OwnBudget_ReturnsOkWithNewLimit()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateBudgetAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put, BudgetTestHelper.BudgetUrl(created.Id), token, BudgetTestHelper.BudgetBody(category.Id, limitAmount: UpdatedLimit));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.ReadJsonAsync();
        body.GetProperty("id").GetInt32().ShouldBe(created.Id);
        body.GetProperty("limitAmount").GetRawText().ShouldBe("200.00");
        body.GetProperty("categoryName").GetString().ShouldBe(category.Name);
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task Update_ChangingCategoryYearAndMonth_ReturnsOkWithNewValues()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var otherCategory = await client.CreateCategoryAsync(token, "Transporte");
        var created = await client.CreateBudgetAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put,
            BudgetTestHelper.BudgetUrl(created.Id),
            token,
            BudgetTestHelper.BudgetBody(otherCategory.Id, BudgetTestHelper.DemoYear + 1, BudgetTestHelper.DemoMonth - 1));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.ReadJsonAsync();
        body.GetProperty("categoryId").GetInt32().ShouldBe(otherCategory.Id);
        body.GetProperty("categoryName").GetString().ShouldBe(otherCategory.Name);
        body.GetProperty("year").GetInt32().ShouldBe(BudgetTestHelper.DemoYear + 1);
        body.GetProperty("month").GetInt32().ShouldBe(BudgetTestHelper.DemoMonth - 1);
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task Update_KeepingOwnCombination_ReturnsOk()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateBudgetAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put, BudgetTestHelper.BudgetUrl(created.Id), token, BudgetTestHelper.BudgetBody(category.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task Update_TowardsUsedCombination_ReturnsConflictAndKeepsBudget()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        await client.CreateBudgetAsync(token, category.Id);
        var other = await client.CreateBudgetAsync(token, category.Id, month: BudgetTestHelper.DemoMonth - 1);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put, BudgetTestHelper.BudgetUrl(other.Id), token, BudgetTestHelper.BudgetBody(category.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await response.ReadJsonAsync()).GetProperty("detail").GetString().ShouldBe(DuplicateMessage);
        var stored = await client.GetWithTokenAsync(BudgetTestHelper.BudgetUrl(other.Id), token);
        var budget = await stored.Content.ReadFromJsonAsync<BudgetResponse>(BudgetTestHelper.JsonOptions, TestContext.Current.CancellationToken);
        budget.ShouldBe(other);
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task Update_InvalidRequest_ReturnsBadRequestAndKeepsBudget()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateBudgetAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put, BudgetTestHelper.BudgetUrl(created.Id), token, BudgetTestHelper.BudgetBody(category.Id, limitAmount: 0));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty("LimitAmount", out _).ShouldBeTrue();
        var stored = await client.GetWithTokenAsync(BudgetTestHelper.BudgetUrl(created.Id), token);
        var budget = await stored.Content.ReadFromJsonAsync<BudgetResponse>(BudgetTestHelper.JsonOptions, TestContext.Current.CancellationToken);
        budget.ShouldBe(created);
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put, BudgetTestHelper.BudgetUrl(int.MaxValue), token, BudgetTestHelper.BudgetBody(category.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task Update_BudgetOfAnotherUser_ReturnsNotFoundAndKeepsBudget()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await client.CreateCategoryAsync(token);
        var otherCategory = await client.CreateCategoryAsync(otherToken);
        var created = await client.CreateBudgetAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put,
            BudgetTestHelper.BudgetUrl(created.Id),
            otherToken,
            BudgetTestHelper.BudgetBody(otherCategory.Id, limitAmount: UpdatedLimit));

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var stored = await client.GetWithTokenAsync(BudgetTestHelper.BudgetUrl(created.Id), token);
        var budget = await stored.Content.ReadFromJsonAsync<BudgetResponse>(BudgetTestHelper.JsonOptions, TestContext.Current.CancellationToken);
        budget.ShouldBe(created);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task Update_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync(BudgetTestHelper.BudgetUrl(1), BudgetTestHelper.BudgetBody(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task Delete_OwnBudget_ReturnsNoContentAndThenNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateBudgetAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, BudgetTestHelper.BudgetUrl(created.Id), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var afterDelete = await client.GetWithTokenAsync(BudgetTestHelper.BudgetUrl(created.Id), token);
        afterDelete.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, BudgetTestHelper.BudgetUrl(int.MaxValue), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task Delete_BudgetOfAnotherUser_ReturnsNotFoundAndKeepsBudget()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateBudgetAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, BudgetTestHelper.BudgetUrl(created.Id), otherToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var stored = await client.GetWithTokenAsync(BudgetTestHelper.BudgetUrl(created.Id), token);
        stored.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task Delete_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.DeleteAsync(BudgetTestHelper.BudgetUrl(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
