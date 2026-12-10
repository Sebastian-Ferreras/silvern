namespace Silvern.Application.DTOs.Request.Incomes;

public record UpdateIncomeRequest(
    decimal? Amount,
    DateOnly? Date,
    string? Source,
    string? Description);
