using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Silvern.Application.DTOs.Request.Summary;
using Silvern.Application.DTOs.Response.Summary;
using Silvern.Application.Interfaces.Services;

namespace Silvern.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/summary")]
public sealed class SummaryController(ISummaryService summaryService) : ControllerBase
{
    [HttpGet("{year:int}/{month:int}")]
    [ProducesResponseType<MonthlySummaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMonthly(int year, int month, CancellationToken cancellationToken)
    {
        var summary = await summaryService.GetMonthlyAsync(new MonthlySummaryRequest(year, month), cancellationToken);

        return Ok(summary);
    }
}
