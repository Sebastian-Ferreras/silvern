using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Silvern.Application.DTOs.Response.Expenses;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class ExpensesEndpointsTests
{
    private const string InvalidCategoryMessage = "La categoría no es válida";
    private const decimal SmallestAmount = 0.01m;

    [Trait("Case", "CP-GAS-01")]
    [Trait("Case", "CP-GAS-04")]
    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedWithCategoryNameAndTwoDecimals()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Post, ExpenseTestHelper.ExpensesUrl, token, ExpenseTestHelper.ExpenseBody(category.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var body = await response.ReadJsonAsync();
        body.GetProperty("categoryName").GetString().ShouldBe(category.Name);
        body.GetProperty("paymentMethod").GetString().ShouldBe(ExpenseTestHelper.DemoPaymentMethod);
        body.GetProperty("amount").GetRawText().ShouldBe("12.50");
        body.GetProperty("description").GetString().ShouldBe(ExpenseTestHelper.DemoDescription);
        var id = body.GetProperty("id").GetInt32();
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.AbsolutePath.ShouldBe(ExpenseTestHelper.ExpenseUrl(id));
    }

    [Trait("Case", "CP-GAS-02")]
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Create_NonPositiveAmount_ReturnsBadRequestWithErrors(int amount)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Post, ExpenseTestHelper.ExpensesUrl, token, ExpenseTestHelper.ExpenseBody(category.Id, amount));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty("Amount", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-GAS-02")]
    [Fact]
    public async Task Create_SmallestAmount_ReturnsCreated()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Post, ExpenseTestHelper.ExpensesUrl, token, ExpenseTestHelper.ExpenseBody(category.Id, SmallestAmount));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Trait("Case", "CP-GAS-03")]
    [Fact]
    public async Task Create_UnknownCategory_ReturnsBadRequestOnCategoryId()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Post, ExpenseTestHelper.ExpensesUrl, token, ExpenseTestHelper.ExpenseBody(int.MaxValue));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.GetProperty("CategoryId").EnumerateArray().Select(message => message.GetString()).ShouldBe([InvalidCategoryMessage]);
    }

    [Trait("Case", "CP-GAS-03")]
    [Fact]
    public async Task Create_CategoryOfAnotherUser_ReturnsSameErrorAsUnknownCategory()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var othersCategory = await client.CreateCategoryAsync(otherToken);

        var response = await client.SendWithTokenAsync(HttpMethod.Post, ExpenseTestHelper.ExpensesUrl, token, ExpenseTestHelper.ExpenseBody(othersCategory.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.GetProperty("CategoryId").EnumerateArray().Select(message => message.GetString()).ShouldBe([InvalidCategoryMessage]);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task Create_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(ExpenseTestHelper.ExpensesUrl, ExpenseTestHelper.ExpenseBody(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task GetById_OwnExpense_ReturnsOk()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateExpenseAsync(token, category.Id);

        var response = await client.GetWithTokenAsync(ExpenseTestHelper.ExpenseUrl(created.Id), token);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var expense = await response.Content.ReadFromJsonAsync<ExpenseResponse>(ExpenseTestHelper.JsonOptions, TestContext.Current.CancellationToken);
        expense.ShouldBe(created);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync(ExpenseTestHelper.ExpenseUrl(int.MaxValue), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task GetById_ExpenseOfAnotherUser_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateExpenseAsync(token, category.Id);

        var response = await client.GetWithTokenAsync(ExpenseTestHelper.ExpenseUrl(created.Id), otherToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task GetById_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(ExpenseTestHelper.ExpenseUrl(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
