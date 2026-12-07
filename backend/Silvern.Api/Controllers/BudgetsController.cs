using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Budgets;
using Silvern.Application.DTOs.Response.Budgets;
using Silvern.Application.Interfaces.Services;

namespace Silvern.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/budgets")]
public sealed class BudgetsController(IBudgetService budgetService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResponse<BudgetResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPaged([FromQuery] BudgetFilterRequest filter, CancellationToken cancellationToken)
    {
        var budgets = await budgetService.GetPagedAsync(filter, cancellationToken);

        return Ok(budgets);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<BudgetResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var budget = await budgetService.GetByIdAsync(id, cancellationToken);

        return Ok(budget);
    }

    [HttpPost]
    [ProducesResponseType<BudgetResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateBudgetRequest request, CancellationToken cancellationToken)
    {
        var budget = await budgetService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = budget.Id }, budget);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<BudgetResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, UpdateBudgetRequest request, CancellationToken cancellationToken)
    {
        var budget = await budgetService.UpdateAsync(id, request, cancellationToken);

        return Ok(budget);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await budgetService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
