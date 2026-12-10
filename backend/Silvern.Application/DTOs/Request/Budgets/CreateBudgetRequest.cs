namespace Silvern.Application.DTOs.Request.Budgets;

public record CreateBudgetRequest(
    int? CategoryId,
    int? Year,
    int? Month,
    decimal? LimitAmount);
