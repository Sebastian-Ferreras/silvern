using System.Net;
using Shouldly;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class StatusCodePagesTests
{
    private const string ProblemContentType = "application/problem+json";
    private const string NotFoundTitle = "Recurso no encontrado";
    private const string NotFoundDetail = "El recurso solicitado no existe";

    [Trait("Case", "CP-AUT-11")]
    [Fact]
    public async Task Get_UnknownRoute_ReturnsNotFoundProblem()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/does-not-exist", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.ShouldBe(ProblemContentType);
        var problem = await response.ReadJsonAsync();
        problem.GetProperty("title").GetString().ShouldBe(NotFoundTitle);
        problem.GetProperty("detail").GetString().ShouldBe(NotFoundDetail);
    }

    [Trait("Case", "CP-AUT-11")]
    [Theory]
    [InlineData("/api/expenses/abc")]
    [InlineData("/api/summary/abc/1")]
    [InlineData("/api/categories/99999999999")]
    public async Task Get_RouteConstraintNotMet_ReturnsNotFoundProblem(string url)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync(url, token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.ShouldBe(ProblemContentType);
        var problem = await response.ReadJsonAsync();
        problem.GetProperty("title").GetString().ShouldBe(NotFoundTitle);
        problem.GetProperty("detail").GetString().ShouldBe(NotFoundDetail);
    }

    [Trait("Case", "CP-AUT-12")]
    [Fact]
    public async Task Patch_UnsupportedMethod_ReturnsMethodNotAllowedProblem()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Patch, ExpenseTestHelper.ExpenseUrl(1), token);

        response.StatusCode.ShouldBe(HttpStatusCode.MethodNotAllowed);
        response.Content.Headers.ContentType!.MediaType.ShouldBe(ProblemContentType);
        response.Content.Headers.Allow.ShouldNotBeEmpty();
        var problem = await response.ReadJsonAsync();
        problem.GetProperty("title").GetString().ShouldBe("Método no permitido");
        problem.GetProperty("detail").GetString().ShouldBe("La ruta no admite el método usado");
    }

    [Trait("Case", "CP-AUT-11")]
    [Fact]
    public async Task GetById_UnknownExpense_KeepsSpecificDetail()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync(ExpenseTestHelper.ExpenseUrl(int.MaxValue), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.ReadJsonAsync();
        problem.GetProperty("title").GetString().ShouldBe(NotFoundTitle);
        problem.GetProperty("detail").GetString().ShouldBe("El gasto no existe");
    }
}
