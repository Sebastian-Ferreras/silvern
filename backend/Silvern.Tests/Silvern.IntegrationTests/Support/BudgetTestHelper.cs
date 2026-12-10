using System.Net.Http.Json;
using System.Text.Json;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Response.Budgets;

namespace Silvern.IntegrationTests.Support;

public static class BudgetTestHelper
{
    public const string BudgetsUrl = "/api/budgets";
    public const int DemoYear = 2026;
    public const int DemoMonth = 12;
    public const decimal DemoLimit = 300.5m;

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static string BudgetUrl(int id) => $"{BudgetsUrl}/{id}";

    public static object BudgetBody(
        int? categoryId,
        int? year = DemoYear,
        int? month = DemoMonth,
        decimal? limitAmount = DemoLimit)
    {
        return new
        {
            categoryId,
            year,
            month,
            limitAmount
        };
    }

    public static async Task<BudgetResponse> CreateBudgetAsync(
        this HttpClient client,
        string token,
        int categoryId,
        int year = DemoYear,
        int month = DemoMonth,
        decimal limitAmount = DemoLimit)
    {
        var response = await client.SendWithTokenAsync(HttpMethod.Post, BudgetsUrl, token, BudgetBody(categoryId, year, month, limitAmount));
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<BudgetResponse>(JsonOptions, TestContext.Current.CancellationToken))!;
    }

    public static async Task<PagedResponse<BudgetResponse>> GetBudgetsPageAsync(
        this HttpClient client,
        string token,
        string query = "")
    {
        var response = await client.GetWithTokenAsync($"{BudgetsUrl}{query}", token);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<PagedResponse<BudgetResponse>>(JsonOptions, TestContext.Current.CancellationToken))!;
    }
}
