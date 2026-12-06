using Silvern.Application.DTOs.Common;

namespace Silvern.Application.DTOs.Request.Incomes;

public record IncomeFilterRequest : PaginationParams
{
    public DateOnly? From { get; init; }

    public DateOnly? To { get; init; }
}
