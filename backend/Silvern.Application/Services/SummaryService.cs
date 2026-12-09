using FluentValidation;
using Silvern.Application.DTOs.Request.Summary;
using Silvern.Application.DTOs.Response.Summary;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Interfaces.Services;
using Silvern.Application.Mappings;
using Silvern.Application.Validators.Extensions;
using Silvern.Domain.Entities;

namespace Silvern.Application.Services;

public class SummaryService(
    IExpenseRepository expenseRepository,
    IIncomeRepository incomeRepository,
    IBudgetRepository budgetRepository,
    ICurrentUserService currentUserService,
    IValidator<MonthlySummaryRequest> validator) : ISummaryService
{
    private const int PercentageScale = 2;
    private const decimal PercentageFactor = 100m;

    public async Task<MonthlySummaryResponse> GetMonthlyAsync(MonthlySummaryRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateOrThrowAsync(request, cancellationToken);

        var userId = currentUserService.UserId;
        var from = new DateOnly(request.Year, request.Month, 1);
        var to = from.AddMonths(1).AddDays(-1);

        var expenses = await expenseRepository.GetByPeriodAsync(userId, from, to, cancellationToken);
        var incomes = await incomeRepository.GetByPeriodAsync(userId, from, to, cancellationToken);
        var budgets = await budgetRepository.GetByMonthAsync(userId, request.Year, request.Month, cancellationToken);

        // Suma en memoria porque SQLite no agrega decimal en el servidor
        var categories = BuildCategories(expenses, budgets);
        var totalExpenses = expenses.Sum(expense => expense.Amount);
        var totalIncomes = incomes.Sum(income => income.Amount);

        return new MonthlySummaryResponse(
            request.Year,
            request.Month,
            totalExpenses.ToMoney(),
            totalIncomes.ToMoney(),
            (totalIncomes - totalExpenses).ToMoney(),
            categories,
            categories.Where(category => category.IsOverBudget).ToList());
    }

    private static List<CategorySummaryResponse> BuildCategories(IReadOnlyList<Expense> expenses, IReadOnlyList<Budget> budgets)
    {
        var spentByCategory = expenses
            .GroupBy(expense => expense.CategoryId)
            .ToDictionary(group => group.Key, group => (Name: group.First().Category.Name, Spent: group.Sum(expense => expense.Amount)));

        var budgetByCategory = budgets.ToDictionary(budget => budget.CategoryId);

        var categoryIds = spentByCategory.Keys.Union(budgetByCategory.Keys);

        return categoryIds
            .Select(categoryId =>
            {
                var spent = spentByCategory.TryGetValue(categoryId, out var entry) ? entry.Spent : 0m;
                var name = entry.Name ?? budgetByCategory[categoryId].Category.Name;
                budgetByCategory.TryGetValue(categoryId, out var budget);

                return BuildCategory(categoryId, name, spent, budget?.LimitAmount);
            })
            .OrderByDescending(category => category.Spent)
            .ThenBy(category => category.CategoryName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    private static CategorySummaryResponse BuildCategory(int categoryId, string name, decimal spent, decimal? limit)
    {
        decimal? usedPercentage = limit is null
            ? null
            : decimal.Round(spent / limit.Value * PercentageFactor, PercentageScale, MidpointRounding.AwayFromZero);

        return new CategorySummaryResponse(
            categoryId,
            name,
            spent.ToMoney(),
            limit?.ToMoney(),
            usedPercentage,
            limit is not null && spent > limit.Value);
    }
}
