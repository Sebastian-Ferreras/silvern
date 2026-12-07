using Silvern.Application.DTOs.Common;

namespace Silvern.Application.DTOs.Request.Budgets;

public record BudgetFilterRequest : PaginationParams
{
    public int? Year { get; init; }

    public int? Month { get; init; }
}
