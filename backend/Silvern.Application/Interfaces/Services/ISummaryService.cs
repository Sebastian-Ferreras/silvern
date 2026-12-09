using Silvern.Application.DTOs.Request.Summary;
using Silvern.Application.DTOs.Response.Summary;

namespace Silvern.Application.Interfaces.Services;

public interface ISummaryService
{
    Task<MonthlySummaryResponse> GetMonthlyAsync(MonthlySummaryRequest request, CancellationToken cancellationToken = default);
}
