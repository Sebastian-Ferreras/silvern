using Silvern.Application.DTOs.Request.Expenses;
using Silvern.Domain.Entities;

namespace Silvern.Application.Interfaces.Repositories;

public interface IExpenseRepository
{
    Task<Expense?> GetByIdAsync(int userId, int id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Expense> Items, int TotalCount)> GetPagedAsync(int userId, ExpenseFilterRequest filter, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Expense>> GetByPeriodAsync(int userId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCategoryAsync(int userId, int categoryId, CancellationToken cancellationToken = default);

    Task AddAsync(Expense expense, CancellationToken cancellationToken = default);

    void Remove(Expense expense);
}
