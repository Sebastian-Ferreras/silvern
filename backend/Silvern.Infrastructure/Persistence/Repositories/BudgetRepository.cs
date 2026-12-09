using Microsoft.EntityFrameworkCore;
using Silvern.Application.DTOs.Request.Budgets;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;

namespace Silvern.Infrastructure.Persistence.Repositories;

public class BudgetRepository(AppDbContext context) : IBudgetRepository
{
    public Task<Budget?> GetByIdAsync(int userId, int id, CancellationToken cancellationToken = default)
    {
        return context.Budgets
            .Include(budget => budget.Category)
            .FirstOrDefaultAsync(budget => budget.UserId == userId && budget.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<Budget> Items, int TotalCount)> GetPagedAsync(
        int userId,
        BudgetFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        var query = context.Budgets
            .AsNoTracking()
            .Where(budget => budget.UserId == userId);

        if (filter.Year is not null)
        {
            query = query.Where(budget => budget.Year == filter.Year);
        }

        if (filter.Month is not null)
        {
            query = query.Where(budget => budget.Month == filter.Month);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(budget => budget.Category)
            .OrderByDescending(budget => budget.Year)
            .ThenByDescending(budget => budget.Month)
            .ThenBy(budget => budget.Category.NormalizedName)
            .ThenBy(budget => budget.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Budget>> GetByMonthAsync(
        int userId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return await context.Budgets
            .AsNoTracking()
            .Include(budget => budget.Category)
            .Where(budget => budget.UserId == userId && budget.Year == year && budget.Month == month)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(
        int userId,
        int categoryId,
        int year,
        int month,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return context.Budgets
            .AsNoTracking()
            .AnyAsync(
                budget => budget.UserId == userId
                    && budget.CategoryId == categoryId
                    && budget.Year == year
                    && budget.Month == month
                    && (excludeId == null || budget.Id != excludeId),
                cancellationToken);
    }

    public Task<bool> ExistsByCategoryAsync(int userId, int categoryId, CancellationToken cancellationToken = default)
    {
        return context.Budgets
            .AsNoTracking()
            .AnyAsync(budget => budget.UserId == userId && budget.CategoryId == categoryId, cancellationToken);
    }

    public async Task AddAsync(Budget budget, CancellationToken cancellationToken = default)
    {
        await context.Budgets.AddAsync(budget, cancellationToken);
    }

    public void Remove(Budget budget)
    {
        context.Budgets.Remove(budget);
    }
}
