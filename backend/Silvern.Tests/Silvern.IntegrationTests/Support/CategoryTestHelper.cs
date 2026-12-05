using System.Net.Http.Json;
using Silvern.Application.DTOs.Request.Categories;
using Silvern.Application.DTOs.Response.Categories;

namespace Silvern.IntegrationTests.Support;

public static class CategoryTestHelper
{
    public const string CategoriesUrl = "/api/categories";
    public const string DemoCategoryName = "Comida";
    public const string OtherDemoCategoryName = "Transporte";

    public static string CategoryUrl(int id) => $"{CategoriesUrl}/{id}";

    public static async Task<CategoryResponse> CreateCategoryAsync(
        this HttpClient client,
        string token,
        string name = DemoCategoryName)
    {
        var response = await client.SendWithTokenAsync(HttpMethod.Post, CategoriesUrl, token, new CreateCategoryRequest(name));
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<CategoryResponse>(TestContext.Current.CancellationToken))!;
    }
}
