namespace Silvern.Application.DTOs.Response.Summary;

public record MonthlySummaryResponse(
    int Year,
    int Month,
    decimal TotalExpenses,
    decimal TotalIncomes,
    decimal Balance,
    IReadOnlyList<CategorySummaryResponse> Categories,
    IReadOnlyList<CategorySummaryResponse> OverBudgetCategories);
