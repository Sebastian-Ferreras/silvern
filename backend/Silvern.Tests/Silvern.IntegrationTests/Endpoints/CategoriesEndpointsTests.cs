using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Shouldly;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Categories;
using Silvern.Application.DTOs.Response.Categories;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class CategoriesEndpointsTests
{
    private const string DuplicateMessage = "Ya existe una categoría con ese nombre";
    private const int TooLongNameLength = 51;

    [Trait("Case", "CP-CAT-01")]
    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedWithIdAndName()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Post, CategoryTestHelper.CategoriesUrl, token, new CreateCategoryRequest(CategoryTestHelper.DemoCategoryName));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var category = await response.Content.ReadFromJsonAsync<CategoryResponse>(TestContext.Current.CancellationToken);
        category.ShouldNotBeNull();
        category.Id.ShouldBeGreaterThan(0);
        category.Name.ShouldBe(CategoryTestHelper.DemoCategoryName);
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.AbsolutePath.ShouldBe(CategoryTestHelper.CategoryUrl(category.Id));
    }

    [Trait("Case", "CP-CAT-02")]
    [Theory]
    [InlineData("comida")]
    [InlineData("  COMIDA  ")]
    [InlineData("Comida")]
    public async Task Create_SameNameWithOtherCaseOrSpaces_ReturnsConflict(string name)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Post, CategoryTestHelper.CategoriesUrl, token, new CreateCategoryRequest(name));

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await ReadJsonAsync(response);
        problem.GetProperty("detail").GetString().ShouldBe(DuplicateMessage);
    }

    [Trait("Case", "CP-CAT-03")]
    [Fact]
    public async Task Create_SameNameAsAnotherUser_ReturnsCreated()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Post, CategoryTestHelper.CategoriesUrl, otherToken, new CreateCategoryRequest(CategoryTestHelper.DemoCategoryName));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Trait("Case", "CP-CAT-01")]
    [Theory]
    [InlineData("", "El nombre es obligatorio")]
    [InlineData("   ", "El nombre es obligatorio")]
    [InlineData(null, "El nombre es obligatorio")]
    public async Task Create_EmptyName_ReturnsBadRequestWithErrors(string? name, string expectedMessage)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Post, CategoryTestHelper.CategoriesUrl, token, new CreateCategoryRequest(name));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await ReadJsonAsync(response)).GetProperty("errors");
        errors.GetProperty("Name").EnumerateArray().Select(message => message.GetString()).ShouldBe([expectedMessage]);
    }

    [Trait("Case", "CP-CAT-01")]
    [Fact]
    public async Task Create_NameOver50Characters_ReturnsBadRequestWithErrors()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Post, CategoryTestHelper.CategoriesUrl, token, new CreateCategoryRequest(new string('a', TooLongNameLength)));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await ReadJsonAsync(response)).GetProperty("errors");
        errors.TryGetProperty("Name", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-CAT-01")]
    [Fact]
    public async Task Create_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(CategoryTestHelper.CategoriesUrl, new CreateCategoryRequest(CategoryTestHelper.DemoCategoryName), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-CAT-01")]
    [Fact]
    public async Task GetById_OwnCategory_ReturnsOk()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var created = await client.CreateCategoryAsync(token);

        var response = await client.GetWithTokenAsync(CategoryTestHelper.CategoryUrl(created.Id), token);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var category = await response.Content.ReadFromJsonAsync<CategoryResponse>(TestContext.Current.CancellationToken);
        category.ShouldBe(created);
    }

    [Trait("Case", "CP-CAT-01")]
    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync(CategoryTestHelper.CategoryUrl(int.MaxValue), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-CAT-01")]
    [Fact]
    public async Task GetById_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(CategoryTestHelper.CategoryUrl(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-CAT-04")]
    [Fact]
    public async Task GetPaged_MixedCaseNames_ReturnsAlphabeticalOrderIgnoringCase()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        await client.CreateCategoryAsync(token, "banco");
        await client.CreateCategoryAsync(token, "Zapatos");
        await client.CreateCategoryAsync(token, "Alquiler");

        var page = await GetPageAsync(client, token, CategoryTestHelper.CategoriesUrl);

        page.Items.Select(category => category.Name).ShouldBe(["Alquiler", "banco", "Zapatos"]);
    }

    [Trait("Case", "CP-CAT-04")]
    [Fact]
    public async Task GetPaged_PageAndPageSize_TrimsItemsAndReportsTotals()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        foreach (var name in new[] { "Alquiler", "Banco", "Comida", "Deporte", "Ocio" })
        {
            await client.CreateCategoryAsync(token, name);
        }

        var page = await GetPageAsync(client, token, $"{CategoryTestHelper.CategoriesUrl}?page=2&pageSize=2");

        page.Items.Select(category => category.Name).ShouldBe(["Comida", "Deporte"]);
        page.Page.ShouldBe(2);
        page.PageSize.ShouldBe(2);
        page.TotalCount.ShouldBe(5);
        page.TotalPages.ShouldBe(3);
    }

    [Trait("Case", "CP-CAT-04")]
    [Fact]
    public async Task GetPaged_WithoutQuery_UsesDefaultPagination()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        await client.CreateCategoryAsync(token);

        var page = await GetPageAsync(client, token, CategoryTestHelper.CategoriesUrl);

        page.Page.ShouldBe(PaginationParams.DefaultPage);
        page.PageSize.ShouldBe(PaginationParams.DefaultPageSize);
        page.TotalCount.ShouldBe(1);
        page.TotalPages.ShouldBe(1);
    }

    [Trait("Case", "CP-CAT-04")]
    [Fact]
    public async Task GetPaged_PageBeyondLastPage_ReturnsEmptyItemsWithTotals()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        await client.CreateCategoryAsync(token);

        var page = await GetPageAsync(client, token, $"{CategoryTestHelper.CategoriesUrl}?page=5");

        page.Items.ShouldBeEmpty();
        page.TotalCount.ShouldBe(1);
    }

    [Trait("Case", "CP-CAT-04")]
    [Theory]
    [InlineData("pageSize=101", "PageSize")]
    [InlineData("pageSize=0", "PageSize")]
    [InlineData("page=0", "Page")]
    public async Task GetPaged_OutOfRangePagination_ReturnsBadRequestWithErrors(string query, string expectedField)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync($"{CategoryTestHelper.CategoriesUrl}?{query}", token);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await ReadJsonAsync(response)).GetProperty("errors");
        errors.TryGetProperty(expectedField, out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-CAT-04")]
    [Fact]
    public async Task GetPaged_TwoUsers_ReturnsOnlyOwnCategories()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var otherToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        await client.CreateCategoryAsync(token);
        await client.CreateCategoryAsync(otherToken, CategoryTestHelper.OtherDemoCategoryName);

        var page = await GetPageAsync(client, token, CategoryTestHelper.CategoriesUrl);

        page.Items.Select(category => category.Name).ShouldBe([CategoryTestHelper.DemoCategoryName]);
        page.TotalCount.ShouldBe(1);
    }

    [Trait("Case", "CP-CAT-04")]
    [Fact]
    public async Task GetPaged_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(CategoryTestHelper.CategoriesUrl, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    private static async Task<PagedResponse<CategoryResponse>> GetPageAsync(HttpClient client, string token, string url)
    {
        var response = await client.GetWithTokenAsync(url, token);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        return (await response.Content.ReadFromJsonAsync<PagedResponse<CategoryResponse>>(TestContext.Current.CancellationToken))!;
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
    }
}
