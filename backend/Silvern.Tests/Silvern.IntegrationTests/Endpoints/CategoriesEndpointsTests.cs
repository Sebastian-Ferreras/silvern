using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Categories;
using Silvern.Application.DTOs.Response.Categories;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class CategoriesEndpointsTests
{
    private const string InvalidFormatMessage = "Los parámetros o el cuerpo de la solicitud no tienen un formato válido";
    private const string HasRelatedRecordsMessage = "La categoría tiene gastos o presupuestos asociados";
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
        var problem = await response.ReadJsonAsync();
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
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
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
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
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
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty(expectedField, out _).ShouldBeTrue();
    }

    [Fact]
    public async Task GetPaged_MalformedPageParameter_ReturnsBadRequestWithGenericDetail()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.GetWithTokenAsync($"{CategoryTestHelper.CategoriesUrl}?page=abc", token);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.ReadJsonAsync();
        problem.GetProperty("detail").GetString().ShouldBe(InvalidFormatMessage);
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

    [Trait("Case", "CP-CAT-05")]
    [Fact]
    public async Task Update_NewName_ReturnsOkWithNewName()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var created = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Put, CategoryTestHelper.CategoryUrl(created.Id), token, new UpdateCategoryRequest(CategoryTestHelper.OtherDemoCategoryName));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var category = await response.Content.ReadFromJsonAsync<CategoryResponse>(TestContext.Current.CancellationToken);
        category.ShouldBe(new CategoryResponse(created.Id, CategoryTestHelper.OtherDemoCategoryName));
        var stored = await client.GetWithTokenAsync(CategoryTestHelper.CategoryUrl(created.Id), token);
        (await stored.Content.ReadFromJsonAsync<CategoryResponse>(TestContext.Current.CancellationToken)).ShouldBe(category);
    }

    [Trait("Case", "CP-CAT-05")]
    [Fact]
    public async Task Update_NameOfAnotherCategory_ReturnsConflict()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        await client.CreateCategoryAsync(token);
        var other = await client.CreateCategoryAsync(token, CategoryTestHelper.OtherDemoCategoryName);

        var response = await client.SendWithTokenAsync(HttpMethod.Put, CategoryTestHelper.CategoryUrl(other.Id), token, new UpdateCategoryRequest("  COMIDA "));

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await response.ReadJsonAsync();
        problem.GetProperty("detail").GetString().ShouldBe(DuplicateMessage);
    }

    [Trait("Case", "CP-CAT-05")]
    [Fact]
    public async Task Update_SameNameChangingCase_ReturnsOk()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var created = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Put, CategoryTestHelper.CategoryUrl(created.Id), token, new UpdateCategoryRequest("COMIDA"));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var category = await response.Content.ReadFromJsonAsync<CategoryResponse>(TestContext.Current.CancellationToken);
        category.ShouldBe(new CategoryResponse(created.Id, "COMIDA"));
    }

    [Trait("Case", "CP-CAT-05")]
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task Update_EmptyName_ReturnsBadRequestWithErrors(string? name)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var created = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Put, CategoryTestHelper.CategoryUrl(created.Id), token, new UpdateCategoryRequest(name));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        errors.TryGetProperty("Name", out _).ShouldBeTrue();
    }

    [Trait("Case", "CP-CAT-05")]
    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Put, CategoryTestHelper.CategoryUrl(int.MaxValue), token, new UpdateCategoryRequest(CategoryTestHelper.DemoCategoryName));

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-CAT-05")]
    [Fact]
    public async Task Update_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync(CategoryTestHelper.CategoryUrl(1), new UpdateCategoryRequest(CategoryTestHelper.DemoCategoryName), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-CAT-06")]
    [Fact]
    public async Task Delete_OwnCategory_ReturnsNoContentAndRemovesIt()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var created = await client.CreateCategoryAsync(token);

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, CategoryTestHelper.CategoryUrl(created.Id), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var getResponse = await client.GetWithTokenAsync(CategoryTestHelper.CategoryUrl(created.Id), token);
        getResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var page = await GetPageAsync(client, token, CategoryTestHelper.CategoriesUrl);
        page.Items.ShouldBeEmpty();
        page.TotalCount.ShouldBe(0);
    }

    [Trait("Case", "CP-CAT-07")]
    [Fact]
    public async Task Delete_CategoryWithExpenses_ReturnsConflictAndKeepsCategoryAndExpense()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var expense = await client.CreateExpenseAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, CategoryTestHelper.CategoryUrl(category.Id), token);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await response.ReadJsonAsync();
        problem.GetProperty("detail").GetString().ShouldBe(HasRelatedRecordsMessage);
        var categoryResponse = await client.GetWithTokenAsync(CategoryTestHelper.CategoryUrl(category.Id), token);
        categoryResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var expenseResponse = await client.GetWithTokenAsync(ExpenseTestHelper.ExpenseUrl(expense.Id), token);
        expenseResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Trait("Case", "CP-CAT-08")]
    [Fact]
    public async Task Delete_CategoryWithBudgets_ReturnsConflictAndKeepsCategoryAndBudget()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var category = await client.CreateCategoryAsync(token);
        var budget = await client.CreateBudgetAsync(token, category.Id);

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, CategoryTestHelper.CategoryUrl(category.Id), token);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await response.ReadJsonAsync();
        problem.GetProperty("detail").GetString().ShouldBe(HasRelatedRecordsMessage);
        var categoryResponse = await client.GetWithTokenAsync(CategoryTestHelper.CategoryUrl(category.Id), token);
        categoryResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var budgetResponse = await client.GetWithTokenAsync(BudgetTestHelper.BudgetUrl(budget.Id), token);
        budgetResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Trait("Case", "CP-CAT-06")]
    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();

        var response = await client.SendWithTokenAsync(HttpMethod.Delete, CategoryTestHelper.CategoryUrl(int.MaxValue), token);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Trait("Case", "CP-CAT-06")]
    [Fact]
    public async Task Delete_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.DeleteAsync(CategoryTestHelper.CategoryUrl(1), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Trait("Case", "CP-CAT-09")]
    [Fact]
    public async Task OwnerOnlyEndpoints_CategoryOfAnotherUser_ReturnNotFoundAndLeaveItIntact()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var ownerToken = await client.RegisterAndGetTokenAsync();
        var intruderToken = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await client.CreateCategoryAsync(ownerToken);
        var url = CategoryTestHelper.CategoryUrl(category.Id);

        var getResponse = await client.GetWithTokenAsync(url, intruderToken);
        var putResponse = await client.SendWithTokenAsync(HttpMethod.Put, url, intruderToken, new UpdateCategoryRequest(CategoryTestHelper.OtherDemoCategoryName));
        var deleteResponse = await client.SendWithTokenAsync(HttpMethod.Delete, url, intruderToken);

        getResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        putResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        deleteResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var ownerResponse = await client.GetWithTokenAsync(url, ownerToken);
        ownerResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var stored = await ownerResponse.Content.ReadFromJsonAsync<CategoryResponse>(TestContext.Current.CancellationToken);
        stored.ShouldBe(category);
    }

    private static async Task<PagedResponse<CategoryResponse>> GetPageAsync(HttpClient client, string token, string url)
    {
        var response = await client.GetWithTokenAsync(url, token);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        return (await response.Content.ReadFromJsonAsync<PagedResponse<CategoryResponse>>(TestContext.Current.CancellationToken))!;
    }
}
