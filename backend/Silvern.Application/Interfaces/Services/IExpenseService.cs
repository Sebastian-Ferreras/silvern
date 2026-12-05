using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Expenses;
using Silvern.Application.DTOs.Response.Expenses;

namespace Silvern.Application.Interfaces.Services;

public interface IExpenseService
{
    Task<ExpenseResponse> CreateAsync(CreateExpenseRequest request, CancellationToken cancellationToken = default);

    Task<ExpenseResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PagedResponse<ExpenseResponse>> GetPagedAsync(ExpenseFilterRequest filter, CancellationToken cancellationToken = default);
}
