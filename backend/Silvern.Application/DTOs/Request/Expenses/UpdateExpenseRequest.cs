using Silvern.Domain.Enums;

namespace Silvern.Application.DTOs.Request.Expenses;

public record UpdateExpenseRequest(
    decimal? Amount,
    DateOnly? Date,
    string? Description,
    int? CategoryId,
    PaymentMethod? PaymentMethod);
