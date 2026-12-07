using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Silvern.Application.DTOs.Response.Budgets;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class BudgetsEndpointsTests
{
    private const string InvalidCategoryMessage = "La categoría no es válida";
    private const string DuplicateMessage = "Ya existe un presupuesto para esa categoría en ese mes";
    private const decimal SmallestLimit = 0.01m;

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
}
