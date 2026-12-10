using Microsoft.EntityFrameworkCore;
using Silvern.Application.DTOs.Request.Expenses;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;

namespace Silvern.Infrastructure.Persistence.Repositories;

public class ExpenseRepository(AppDbContext context) : IExpenseRepository
{
    public Task<Expense?> GetByIdAsync(int userId, int id, CancellationToken cancellationToken = default)
    {
        return context.Expenses
            .Include(expense => expense.Category)
            .FirstOrDefaultAsync(expense => expense.UserId == userId && expense.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<Expense> Items, int TotalCount)> GetPagedAsync(
        int userId,
        ExpenseFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        var query = context.Expenses
            .AsNoTracking()
            .Where(expense => expense.UserId == userId);

        if (filter.From is not null)
        {
            query = query.Where(expense => expense.Date >= filter.From);
        }

        if (filter.To is not null)
        {
            query = query.Where(expense => expense.Date <= filter.To);
        }

        if (filter.CategoryId is not null)
        {
            query = query.Where(expense => expense.CategoryId == filter.CategoryId);
        }

        if (filter.PaymentMethod is not null)
        {
            query = query.Where(expense => expense.PaymentMethod == filter.PaymentMethod);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(expense => expense.Category)
            .OrderByDescending(expense => expense.Date)
            .ThenByDescending(expense => expense.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Expense>> GetByPeriodAsync(
        int userId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        return await context.Expenses
            .AsNoTracking()
            .Include(expense => expense.Category)
            .Where(expense => expense.UserId == userId && expense.Date >= from && expense.Date <= to)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsByCategoryAsync(int userId, int categoryId, CancellationToken cancellationToken = default)
    {
        return context.Expenses
            .AsNoTracking()
            .AnyAsync(expense => expense.UserId == userId && expense.CategoryId == categoryId, cancellationToken);
    }

    public async Task AddAsync(Expense expense, CancellationToken cancellationToken = default)
    {
        await context.Expenses.AddAsync(expense, cancellationToken);
    }

    public void Remove(Expense expense)
    {
        context.Expenses.Remove(expense);
    }
}
