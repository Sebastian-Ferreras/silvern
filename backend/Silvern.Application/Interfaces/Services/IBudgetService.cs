using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Budgets;
using Silvern.Application.DTOs.Response.Budgets;

namespace Silvern.Application.Interfaces.Services;

public interface IBudgetService
{
    Task<BudgetResponse> CreateAsync(CreateBudgetRequest request, CancellationToken cancellationToken = default);

    Task<BudgetResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PagedResponse<BudgetResponse>> GetPagedAsync(BudgetFilterRequest filter, CancellationToken cancellationToken = default);

    Task<BudgetResponse> UpdateAsync(int id, UpdateBudgetRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
