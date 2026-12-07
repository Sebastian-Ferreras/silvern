namespace Silvern.Application.DTOs.Response.Budgets;

public record BudgetResponse(
    int Id,
    int Year,
    int Month,
    decimal LimitAmount,
    int CategoryId,
    string CategoryName);
