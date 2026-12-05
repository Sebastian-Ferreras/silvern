using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Shouldly;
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

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
    }
}
