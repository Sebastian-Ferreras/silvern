using Silvern.Application.DTOs.Request.Budgets;
using Silvern.Domain.Entities;

namespace Silvern.Application.Interfaces.Repositories;

public interface IBudgetRepository
{
    Task<Budget?> GetByIdAsync(int userId, int id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Budget> Items, int TotalCount)> GetPagedAsync(int userId, BudgetFilterRequest filter, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Budget>> GetByMonthAsync(int userId, int year, int month, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int userId, int categoryId, int year, int month, int? excludeId = null, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCategoryAsync(int userId, int categoryId, CancellationToken cancellationToken = default);

    Task AddAsync(Budget budget, CancellationToken cancellationToken = default);

    void Remove(Budget budget);
}
