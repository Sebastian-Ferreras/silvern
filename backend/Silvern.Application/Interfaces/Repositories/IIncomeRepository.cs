using Silvern.Application.DTOs.Request.Incomes;
using Silvern.Domain.Entities;

namespace Silvern.Application.Interfaces.Repositories;

public interface IIncomeRepository
{
    Task<Income?> GetByIdAsync(int userId, int id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Income> Items, int TotalCount)> GetPagedAsync(int userId, IncomeFilterRequest filter, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Income>> GetByPeriodAsync(int userId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);

    Task AddAsync(Income income, CancellationToken cancellationToken = default);

    void Remove(Income income);
}
