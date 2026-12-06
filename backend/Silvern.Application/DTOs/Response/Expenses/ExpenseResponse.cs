using Silvern.Domain.Enums;

namespace Silvern.Application.DTOs.Response.Expenses;

public record ExpenseResponse(
    int Id,
    decimal Amount,
    DateOnly Date,
    string? Description,
    int CategoryId,
    string CategoryName,
    PaymentMethod PaymentMethod);
