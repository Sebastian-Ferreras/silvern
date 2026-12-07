namespace Silvern.Application.DTOs.Request.Budgets;

public record UpdateBudgetRequest(
    int? CategoryId,
    int? Year,
    int? Month,
    decimal? LimitAmount);
