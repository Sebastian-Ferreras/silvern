using Microsoft.EntityFrameworkCore;
using Silvern.Application.DTOs.Request.Incomes;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;

namespace Silvern.Infrastructure.Persistence.Repositories;

public class IncomeRepository(AppDbContext context) : IIncomeRepository
{
    public Task<Income?> GetByIdAsync(int userId, int id, CancellationToken cancellationToken = default)
    {
        return context.Incomes
            .FirstOrDefaultAsync(income => income.UserId == userId && income.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<Income> Items, int TotalCount)> GetPagedAsync(
        int userId,
        IncomeFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        var query = context.Incomes
            .AsNoTracking()
            .Where(income => income.UserId == userId);

        if (filter.From is not null)
        {
            query = query.Where(income => income.Date >= filter.From);
        }

        if (filter.To is not null)
        {
            query = query.Where(income => income.Date <= filter.To);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(income => income.Date)
            .ThenByDescending(income => income.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Income>> GetByPeriodAsync(
        int userId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        return await context.Incomes
            .AsNoTracking()
            .Where(income => income.UserId == userId && income.Date >= from && income.Date <= to)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Income income, CancellationToken cancellationToken = default)
    {
        await context.Incomes.AddAsync(income, cancellationToken);
    }

    public void Remove(Income income)
    {
        context.Incomes.Remove(income);
    }
}
