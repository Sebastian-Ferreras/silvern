using Silvern.Application.DTOs.Common;
using Silvern.Domain.Enums;

namespace Silvern.Application.DTOs.Request.Expenses;

public record ExpenseFilterRequest : PaginationParams
{
    public DateOnly? From { get; init; }

    public DateOnly? To { get; init; }

    public int? CategoryId { get; init; }

    public PaymentMethod? PaymentMethod { get; init; }
}
