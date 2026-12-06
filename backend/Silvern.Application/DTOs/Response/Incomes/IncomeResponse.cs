namespace Silvern.Application.DTOs.Response.Incomes;

public record IncomeResponse(
    int Id,
    decimal Amount,
    DateOnly Date,
    string Source,
    string? Description);
