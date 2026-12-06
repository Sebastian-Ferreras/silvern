using System.Net.Http.Json;
using System.Text.Json;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Response.Incomes;

namespace Silvern.IntegrationTests.Support;

public static class IncomeTestHelper
{
    public const string IncomesUrl = "/api/incomes";
    public const decimal DemoAmount = 12.5m;
    public const string DemoSource = "Salario";
    public const string DemoDescription = "Pago mensual";
    public static readonly DateOnly DemoDate = new(2026, 11, 15);

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static string IncomeUrl(int id) => $"{IncomesUrl}/{id}";

    public static object IncomeBody(
        decimal? amount = DemoAmount,
        string? source = DemoSource,
        string? description = DemoDescription,
        DateOnly? date = null)
    {
        return new
        {
            amount,
            date = date ?? DemoDate,
            source,
            description
        };
    }

    public static async Task<IncomeResponse> CreateIncomeAsync(
        this HttpClient client,
        string token,
        decimal amount = DemoAmount,
        DateOnly? date = null,
        string source = DemoSource)
    {
        var response = await client.SendWithTokenAsync(HttpMethod.Post, IncomesUrl, token, IncomeBody(amount, source, date: date));
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<IncomeResponse>(JsonOptions, TestContext.Current.CancellationToken))!;
    }

    public static async Task<PagedResponse<IncomeResponse>> GetIncomesPageAsync(
        this HttpClient client,
        string token,
        string query = "")
    {
        var response = await client.GetWithTokenAsync($"{IncomesUrl}{query}", token);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<PagedResponse<IncomeResponse>>(JsonOptions, TestContext.Current.CancellationToken))!;
    }
}
