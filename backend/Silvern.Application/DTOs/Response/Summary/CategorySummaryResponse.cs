namespace Silvern.Application.DTOs.Response.Summary;

public record CategorySummaryResponse(
    int CategoryId,
    string CategoryName,
    decimal Spent,
    decimal? Budget,
    decimal? UsedPercentage,
    bool IsOverBudget);
