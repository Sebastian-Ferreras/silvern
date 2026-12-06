using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Response.Expenses;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class ExpensesEndpointsTests
{
    private const string InvalidCategoryMessage = "La categoría no es válida";
    private const decimal SmallestAmount = 0.01m;
    private const string InvalidFormatMessage = "Los parámetros o el cuerpo de la solicitud no tienen un formato válido";
    private const string OtherPaymentMethod = "Cash";
    private const string UpdatedDescription = "Cena";
    private const decimal UpdatedAmount = 30m;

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

    [Trait("Case", "CP-GAS-06")]
    [Fact]
    public async Task GetPaged_WithoutQuery_ReturnsFirstPageWithDefaultsAndTotals()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        const int expenseCount = 21;
        for (var index = 0; index < expenseCount; index++)
        {
            await client.CreateExpenseAsync(token, category.Id);
        }

        var page = await client.GetExpensesPageAsync(token);

        page.Page.ShouldBe(PaginationParams.DefaultPage);
        page.PageSize.ShouldBe(PaginationParams.DefaultPageSize);
        page.Items.Count.ShouldBe(PaginationParams.DefaultPageSize);
        page.TotalCount.ShouldBe(expenseCount);
        page.TotalPages.ShouldBe(2);
    }

    [Trait("Case", "CP-GAS-06")]
    [Fact]
    public async Task GetPaged_DateRange_IncludesBothEnds()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var from = ExpenseTestHelper.DemoDate;
        var to = from.AddDays(2);
        await client.CreateExpenseAsync(token, category.Id, date: from.AddDays(-1));
        var first = await client.CreateExpenseAsync(token, category.Id, date: from);
        var middle = await client.CreateExpenseAsync(token, category.Id, date: from.AddDays(1));
        var last = await client.CreateExpenseAsync(token, category.Id, date: to);
        await client.CreateExpenseAsync(token, category.Id, date: to.AddDays(1));

        var page = await client.GetExpensesPageAsync(token, $"?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}");

        page.Items.Select(expense => expense.Id).ShouldBe([last.Id, middle.Id, first.Id]);
        page.TotalCount.ShouldBe(3);
    }

    [Trait("Case", "CP-GAS-07")]
    [Fact]
    public async Task GetPaged_CategoryAndPaymentMethod_ReturnsOnlyMatchingExpenses()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var otherCategory = await client.CreateCategoryAsync(token, CategoryTestHelper.OtherDemoCategoryName);
        var match = await client.CreateExpenseAsync(token, category.Id, paymentMethod: OtherPaymentMethod);
        await client.CreateExpenseAsync(token, category.Id);
        await client.CreateExpenseAsync(token, otherCategory.Id, paymentMethod: OtherPaymentMethod);

        var page = await client.GetExpensesPageAsync(token, $"?categoryId={category.Id}&paymentMethod={OtherPaymentMethod}");

        page.Items.Select(expense => expense.Id).ShouldBe([match.Id]);
        page.TotalCount.ShouldBe(1);
    }

    [Trait("Case", "CP-GAS-08")]
    [Fact]
    public async Task GetPaged_FromAfterTo_ReturnsBadRequestOnFrom()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync($"{ExpenseTestHelper.ExpensesUrl}?from=2026-11-20&to=2026-11-10", token);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty("From", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-GAS-09")]
    [Fact]
    public async Task GetPaged_PageAndPageSize_TrimsItemsAndReportsTotals()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var created = new List<ExpenseResponse>();
        for (var index = 0; index < 5; index++)
        {
            created.Add(await client.CreateExpenseAsync(token, category.Id, date: ExpenseTestHelper.DemoDate.AddDays(index)));
        }

        var page = await client.GetExpensesPageAsync(token, "?page=2&pageSize=2");

        page.Items.Select(expense => expense.Id).ShouldBe([created[2].Id, created[1].Id]);
        page.Page.ShouldBe(2);
        page.PageSize.ShouldBe(2);
        page.TotalCount.ShouldBe(5);
        page.TotalPages.ShouldBe(3);
    }

    [Trait("Case", "CP-GAS-10")]
    [Theory]
    [InlineData("pageSize=101", "PageSize")]
    [InlineData("pageSize=0", "PageSize")]
    [InlineData("page=0", "Page")]
    public async Task GetPaged_OutOfRangePagination_ReturnsBadRequestWithErrors(string query, string expectedField)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync($"{ExpenseTestHelper.ExpensesUrl}?{query}", token);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty(expectedField, out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-GAS-10")]
    [Fact]
    public async Task GetPaged_UnknownPaymentMethod_ReturnsBadRequestWithGenericDetail()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync($"{ExpenseTestHelper.ExpensesUrl}?paymentMethod=Bitcoin", token);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.ReadJsonAsync()).GetProperty("detail").GetString().ShouldBe(InvalidFormatMessage);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task GetPaged_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(ExpenseTestHelper.ExpensesUrl, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task GetPaged_TwoUsers_ReturnsOnlyOwnExpenses()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await client.CreateCategoryAsync(token);
        var otherCategory = await client.CreateCategoryAsync(otherToken);
        var own = await client.CreateExpenseAsync(token, category.Id);
        await client.CreateExpenseAsync(otherToken, otherCategory.Id);

        var page = await client.GetExpensesPageAsync(token);

        page.Items.Select(expense => expense.Id).ShouldBe([own.Id]);
        page.TotalCount.ShouldBe(1);
    }

    [Trait("Case", "CP-GAS-05")]
    [Fact]
    public async Task Update_AllFieldsAndNewCategory_ReturnsOkWithNewValues()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var newCategory = await client.CreateCategoryAsync(token, CategoryTestHelper.OtherDemoCategoryName);
        var created = await client.CreateExpenseAsync(token, category.Id);
        var newDate = ExpenseTestHelper.DemoDate.AddDays(3);
        var body = ExpenseTestHelper.ExpenseBody(newCategory.Id, UpdatedAmount, OtherPaymentMethod, UpdatedDescription, newDate);

        var response = await client.SendWithTokenAsync(HttpMethod.Put, ExpenseTestHelper.ExpenseUrl(created.Id), token, body);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var expense = await response.Content.ReadFromJsonAsync<ExpenseResponse>(ExpenseTestHelper.JsonOptions, TestContext.Current.CancellationToken);
        expense.ShouldNotBeNull();
        expense.Id.ShouldBe(created.Id);
        expense.Amount.ShouldBe(UpdatedAmount);
        expense.Date.ShouldBe(newDate);
        expense.Description.ShouldBe(UpdatedDescription);
        expense.CategoryId.ShouldBe(newCategory.Id);
        expense.CategoryName.ShouldBe(newCategory.Name);
        expense.PaymentMethod.ToString().ShouldBe(OtherPaymentMethod);
        var stored = await client.GetWithTokenAsync(ExpenseTestHelper.ExpenseUrl(created.Id), token);
        (await stored.Content.ReadFromJsonAsync<ExpenseResponse>(ExpenseTestHelper.JsonOptions, TestContext.Current.CancellationToken)).ShouldBe(expense);
    }

    [Trait("Case", "CP-GAS-05")]
    [Fact]
    public async Task Update_NonPositiveAmount_ReturnsBadRequestWithErrors()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateExpenseAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(HttpMethod.Put, ExpenseTestHelper.ExpenseUrl(created.Id), token, ExpenseTestHelper.ExpenseBody(category.Id, 0));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty("Amount", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-GAS-05")]
    [Fact]
    public async Task Update_CategoryOfAnotherUser_ReturnsBadRequestOnCategoryId()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await client.CreateCategoryAsync(token);
        var othersCategory = await client.CreateCategoryAsync(otherToken);
        var created = await client.CreateExpenseAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(HttpMethod.Put, ExpenseTestHelper.ExpenseUrl(created.Id), token, ExpenseTestHelper.ExpenseBody(othersCategory.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.GetProperty("CategoryId").EnumerateArray().Select(message => message.GetString()).ShouldBe([InvalidCategoryMessage]);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Put, ExpenseTestHelper.ExpenseUrl(int.MaxValue), token, ExpenseTestHelper.ExpenseBody(category.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task Update_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync(ExpenseTestHelper.ExpenseUrl(1), ExpenseTestHelper.ExpenseBody(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task Update_ExpenseOfAnotherUser_ReturnsNotFoundAndKeepsExpense()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await client.CreateCategoryAsync(token);
        var otherCategory = await client.CreateCategoryAsync(otherToken);
        var created = await client.CreateExpenseAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(HttpMethod.Put, ExpenseTestHelper.ExpenseUrl(created.Id), otherToken, ExpenseTestHelper.ExpenseBody(otherCategory.Id, UpdatedAmount));

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var stored = await client.GetWithTokenAsync(ExpenseTestHelper.ExpenseUrl(created.Id), token);
        (await stored.Content.ReadFromJsonAsync<ExpenseResponse>(ExpenseTestHelper.JsonOptions, TestContext.Current.CancellationToken)).ShouldBe(created);
    }

    [Trait("Case", "CP-GAS-05")]
    [Fact]
    public async Task Delete_OwnExpense_ReturnsNoContentAndThenNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateExpenseAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, ExpenseTestHelper.ExpenseUrl(created.Id), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var afterwards = await client.GetWithTokenAsync(ExpenseTestHelper.ExpenseUrl(created.Id), token);
        afterwards.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, ExpenseTestHelper.ExpenseUrl(int.MaxValue), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task Delete_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.DeleteAsync(ExpenseTestHelper.ExpenseUrl(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-GAS-11")]
    [Fact]
    public async Task Delete_ExpenseOfAnotherUser_ReturnsNotFoundAndKeepsExpense()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await client.CreateCategoryAsync(token);
        var created = await client.CreateExpenseAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, ExpenseTestHelper.ExpenseUrl(created.Id), otherToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var stored = await client.GetWithTokenAsync(ExpenseTestHelper.ExpenseUrl(created.Id), token);
        stored.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
