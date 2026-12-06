using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Incomes;
using Silvern.Application.DTOs.Response.Incomes;
using Silvern.Application.Interfaces.Services;

namespace Silvern.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/incomes")]
public sealed class IncomesController(IIncomeService incomeService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResponse<IncomeResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPaged([FromQuery] IncomeFilterRequest filter, CancellationToken cancellationToken)
    {
        var incomes = await incomeService.GetPagedAsync(filter, cancellationToken);

        return Ok(incomes);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<IncomeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var income = await incomeService.GetByIdAsync(id, cancellationToken);

        return Ok(income);
    }

    [HttpPost]
    [ProducesResponseType<IncomeResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(CreateIncomeRequest request, CancellationToken cancellationToken)
    {
        var income = await incomeService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = income.Id }, income);
    }
}
