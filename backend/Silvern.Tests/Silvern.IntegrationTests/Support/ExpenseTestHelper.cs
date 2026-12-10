using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Response.Expenses;

namespace Silvern.IntegrationTests.Support;

public static class ExpenseTestHelper
{
    public const string ExpensesUrl = "/api/expenses";
    public const decimal DemoAmount = 12.5m;
    public const string DemoDescription = "Almuerzo";
    public const string DemoPaymentMethod = "Card";
    public static readonly DateOnly DemoDate = new(2026, 11, 15);

    // El cliente deserializa el enum de la respuesta, que la API emite como texto
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static string ExpenseUrl(int id) => $"{ExpensesUrl}/{id}";

    // El cliente de pruebas serializa los enums como entero y la API solo los acepta como texto
    public static object ExpenseBody(
        int? categoryId,
        decimal? amount = DemoAmount,
        string? paymentMethod = DemoPaymentMethod,
        string? description = DemoDescription,
        DateOnly? date = null)
    {
        return new
        {
            amount,
            date = date ?? DemoDate,
            description,
            categoryId,
            paymentMethod
        };
    }

    public static async Task<ExpenseResponse> CreateExpenseAsync(
        this HttpClient client,
        string token,
        int categoryId,
        decimal amount = DemoAmount,
        DateOnly? date = null,
        string paymentMethod = DemoPaymentMethod)
    {
        var response = await client.SendWithTokenAsync(HttpMethod.Post, ExpensesUrl, token, ExpenseBody(categoryId, amount, paymentMethod, date: date));
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<ExpenseResponse>(JsonOptions, TestContext.Current.CancellationToken))!;
    }

    public static async Task<PagedResponse<ExpenseResponse>> GetExpensesPageAsync(
        this HttpClient client,
        string token,
        string query = "")
    {
        var response = await client.GetWithTokenAsync($"{ExpensesUrl}{query}", token);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<PagedResponse<ExpenseResponse>>(JsonOptions, TestContext.Current.CancellationToken))!;
    }
}
