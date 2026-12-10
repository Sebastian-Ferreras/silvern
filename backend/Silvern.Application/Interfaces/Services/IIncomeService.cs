using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Incomes;
using Silvern.Application.DTOs.Response.Incomes;

namespace Silvern.Application.Interfaces.Services;

public interface IIncomeService
{
    Task<IncomeResponse> CreateAsync(CreateIncomeRequest request, CancellationToken cancellationToken = default);

    Task<IncomeResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PagedResponse<IncomeResponse>> GetPagedAsync(IncomeFilterRequest filter, CancellationToken cancellationToken = default);

    Task<IncomeResponse> UpdateAsync(int id, UpdateIncomeRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
