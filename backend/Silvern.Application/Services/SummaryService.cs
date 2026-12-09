using FluentValidation;
using Silvern.Application.DTOs.Request.Summary;
using Silvern.Application.DTOs.Response.Summary;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Interfaces.Services;
using Silvern.Application.Mappings;
using Silvern.Application.Validators.Extensions;

namespace Silvern.Application.Services;

public class SummaryService(
    IExpenseRepository expenseRepository,
    IIncomeRepository incomeRepository,
    ICurrentUserService currentUserService,
    IValidator<MonthlySummaryRequest> validator) : ISummaryService
{
    public async Task<MonthlySummaryResponse> GetMonthlyAsync(MonthlySummaryRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateOrThrowAsync(request, cancellationToken);

        var userId = currentUserService.UserId;
        var from = new DateOnly(request.Year, request.Month, 1);
        var to = from.AddMonths(1).AddDays(-1);

        var expenses = await expenseRepository.GetByPeriodAsync(userId, from, to, cancellationToken);
        var incomes = await incomeRepository.GetByPeriodAsync(userId, from, to, cancellationToken);

        // Suma en memoria porque SQLite no agrega decimal en el servidor
        var totalExpenses = expenses.Sum(expense => expense.Amount);
        var totalIncomes = incomes.Sum(income => income.Amount);

        return new MonthlySummaryResponse(
            request.Year,
            request.Month,
            totalExpenses.ToMoney(),
            totalIncomes.ToMoney(),
            (totalIncomes - totalExpenses).ToMoney());
    }
}
