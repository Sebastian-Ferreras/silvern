using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Response.Incomes;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class IncomesEndpointsTests
{
    private const decimal SmallestAmount = 0.01m;

    [Trait("Case", "CP-ING-01")]
    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedWithTwoDecimals()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Post, IncomeTestHelper.IncomesUrl, token, IncomeTestHelper.IncomeBody());

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var body = await response.ReadJsonAsync();
        body.GetProperty("amount").GetRawText().ShouldBe("12.50");
        body.GetProperty("source").GetString().ShouldBe(IncomeTestHelper.DemoSource);
        body.GetProperty("description").GetString().ShouldBe(IncomeTestHelper.DemoDescription);
        var id = body.GetProperty("id").GetInt32();
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.AbsolutePath.ShouldBe(IncomeTestHelper.IncomeUrl(id));
    }

    [Trait("Case", "CP-ING-02")]
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Create_NonPositiveAmount_ReturnsBadRequestWithErrors(int amount)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Post, IncomeTestHelper.IncomesUrl, token, IncomeTestHelper.IncomeBody(amount));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty("Amount", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-ING-02")]
    [Fact]
    public async Task Create_SmallestAmount_ReturnsCreated()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Post, IncomeTestHelper.IncomesUrl, token, IncomeTestHelper.IncomeBody(SmallestAmount));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Trait("Case", "CP-ING-02")]
    [Fact]
    public async Task Create_EmptySource_ReturnsBadRequestOnSource()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Post, IncomeTestHelper.IncomesUrl, token, IncomeTestHelper.IncomeBody(source: ""));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty("Source", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-ING-01")]
    [Fact]
    public async Task Create_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(IncomeTestHelper.IncomesUrl, IncomeTestHelper.IncomeBody(), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-ING-03")]
    [Fact]
    public async Task GetById_OwnIncome_ReturnsOk()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var created = await client.CreateIncomeAsync(token);

        var response = await client.GetWithTokenAsync(IncomeTestHelper.IncomeUrl(created.Id), token);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var income = await response.Content.ReadFromJsonAsync<IncomeResponse>(IncomeTestHelper.JsonOptions, TestContext.Current.CancellationToken);
        income.ShouldBe(created);
    }

    [Trait("Case", "CP-ING-03")]
    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync(IncomeTestHelper.IncomeUrl(int.MaxValue), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task GetById_IncomeOfAnotherUser_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var created = await client.CreateIncomeAsync(token);

        var response = await client.GetWithTokenAsync(IncomeTestHelper.IncomeUrl(created.Id), otherToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task GetById_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(IncomeTestHelper.IncomeUrl(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-ING-04")]
    [Fact]
    public async Task GetPaged_WithoutQuery_ReturnsFirstPageWithDefaultsAndTotals()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        const int incomeCount = 21;
        for (var index = 0; index < incomeCount; index++)
        {
            await client.CreateIncomeAsync(token);
        }

        var page = await client.GetIncomesPageAsync(token);

        page.Page.ShouldBe(PaginationParams.DefaultPage);
        page.PageSize.ShouldBe(PaginationParams.DefaultPageSize);
        page.Items.Count.ShouldBe(PaginationParams.DefaultPageSize);
        page.TotalCount.ShouldBe(incomeCount);
        page.TotalPages.ShouldBe(2);
    }

    [Trait("Case", "CP-ING-04")]
    [Fact]
    public async Task GetPaged_DateRange_IncludesBothEnds()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var from = IncomeTestHelper.DemoDate;
        var to = from.AddDays(2);
        await client.CreateIncomeAsync(token, date: from.AddDays(-1));
        var first = await client.CreateIncomeAsync(token, date: from);
        var middle = await client.CreateIncomeAsync(token, date: from.AddDays(1));
        var last = await client.CreateIncomeAsync(token, date: to);
        await client.CreateIncomeAsync(token, date: to.AddDays(1));

        var page = await client.GetIncomesPageAsync(token, $"?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}");

        page.Items.Select(income => income.Id).ShouldBe([last.Id, middle.Id, first.Id]);
        page.TotalCount.ShouldBe(3);
    }

    [Trait("Case", "CP-ING-04")]
    [Fact]
    public async Task GetPaged_PageAndPageSize_TrimsItemsAndReportsTotals()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var created = new List<IncomeResponse>();
        for (var index = 0; index < 5; index++)
        {
            created.Add(await client.CreateIncomeAsync(token, date: IncomeTestHelper.DemoDate.AddDays(index)));
        }

        var page = await client.GetIncomesPageAsync(token, "?page=2&pageSize=2");

        page.Items.Select(income => income.Id).ShouldBe([created[2].Id, created[1].Id]);
        page.Page.ShouldBe(2);
        page.PageSize.ShouldBe(2);
        page.TotalCount.ShouldBe(5);
        page.TotalPages.ShouldBe(3);
    }

    [Trait("Case", "CP-ING-04")]
    [Fact]
    public async Task GetPaged_FromAfterTo_ReturnsBadRequestOnFrom()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync($"{IncomeTestHelper.IncomesUrl}?from=2026-11-20&to=2026-11-10", token);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty("From", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-ING-04")]
    [Theory]
    [InlineData("pageSize=101", "PageSize")]
    [InlineData("pageSize=0", "PageSize")]
    [InlineData("page=0", "Page")]
    public async Task GetPaged_OutOfRangePagination_ReturnsBadRequestWithErrors(string query, string expectedField)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync($"{IncomeTestHelper.IncomesUrl}?{query}", token);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty(expectedField, out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task GetPaged_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(IncomeTestHelper.IncomesUrl, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task GetPaged_TwoUsers_ReturnsOnlyOwnIncomes()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var own = await client.CreateIncomeAsync(token);
        await client.CreateIncomeAsync(otherToken);

        var page = await client.GetIncomesPageAsync(token);

        page.Items.Select(income => income.Id).ShouldBe([own.Id]);
        page.TotalCount.ShouldBe(1);
    }

    [Trait("Case", "CP-ING-03")]
    [Fact]
    public async Task Update_OwnIncome_ReturnsOkWithAllFields()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var created = await client.CreateIncomeAsync(token);
        var newDate = IncomeTestHelper.DemoDate.AddDays(3);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put,
            IncomeTestHelper.IncomeUrl(created.Id),
            token,
            IncomeTestHelper.IncomeBody(20m, "Freelance", "Proyecto web", newDate));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.ReadJsonAsync();
        body.GetProperty("id").GetInt32().ShouldBe(created.Id);
        body.GetProperty("amount").GetRawText().ShouldBe("20.00");
        body.GetProperty("date").GetString().ShouldBe(newDate.ToString("yyyy-MM-dd"));
        body.GetProperty("source").GetString().ShouldBe("Freelance");
        body.GetProperty("description").GetString().ShouldBe("Proyecto web");
    }

    [Trait("Case", "CP-ING-03")]
    [Fact]
    public async Task Update_InvalidRequest_ReturnsBadRequestAndKeepsIncome()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var created = await client.CreateIncomeAsync(token);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put,
            IncomeTestHelper.IncomeUrl(created.Id),
            token,
            IncomeTestHelper.IncomeBody(0m));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty("Amount", out _).ShouldBeTrue();
        var stored = await client.GetWithTokenAsync(IncomeTestHelper.IncomeUrl(created.Id), token);
        var income = await stored.Content.ReadFromJsonAsync<IncomeResponse>(IncomeTestHelper.JsonOptions, TestContext.Current.CancellationToken);
        income.ShouldBe(created);
    }

    [Trait("Case", "CP-ING-03")]
    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put,
            IncomeTestHelper.IncomeUrl(int.MaxValue),
            token,
            IncomeTestHelper.IncomeBody());

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task Update_IncomeOfAnotherUser_ReturnsNotFoundAndKeepsIncome()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var created = await client.CreateIncomeAsync(token);

        var response = await client.SendWithTokenAsync(
            HttpMethod.Put,
            IncomeTestHelper.IncomeUrl(created.Id),
            otherToken,
            IncomeTestHelper.IncomeBody(99m, "Ajeno"));

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var stored = await client.GetWithTokenAsync(IncomeTestHelper.IncomeUrl(created.Id), token);
        var income = await stored.Content.ReadFromJsonAsync<IncomeResponse>(IncomeTestHelper.JsonOptions, TestContext.Current.CancellationToken);
        income.ShouldBe(created);
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task Update_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync(IncomeTestHelper.IncomeUrl(1), IncomeTestHelper.IncomeBody(), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-ING-03")]
    [Fact]
    public async Task Delete_OwnIncome_ReturnsNoContentAndThenNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var created = await client.CreateIncomeAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, IncomeTestHelper.IncomeUrl(created.Id), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var afterDelete = await client.GetWithTokenAsync(IncomeTestHelper.IncomeUrl(created.Id), token);
        afterDelete.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-ING-03")]
    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, IncomeTestHelper.IncomeUrl(int.MaxValue), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task Delete_IncomeOfAnotherUser_ReturnsNotFoundAndKeepsIncome()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var created = await client.CreateIncomeAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, IncomeTestHelper.IncomeUrl(created.Id), otherToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var stored = await client.GetWithTokenAsync(IncomeTestHelper.IncomeUrl(created.Id), token);
        stored.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task Delete_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.DeleteAsync(IncomeTestHelper.IncomeUrl(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
