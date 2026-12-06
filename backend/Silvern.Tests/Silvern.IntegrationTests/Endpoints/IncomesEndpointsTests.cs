using System.Net;
using System.Net.Http.Json;
using Shouldly;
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
}
