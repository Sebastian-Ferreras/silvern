namespace Silvern.Application.DTOs.Request.Incomes;

public record CreateIncomeRequest(
    decimal? Amount,
    DateOnly? Date,
    string? Source,
    string? Description);
