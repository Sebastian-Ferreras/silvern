using Silvern.Application.DTOs.Response.Budgets;
using Silvern.Domain.Entities;

namespace Silvern.Application.Mappings;

public static class BudgetMappings
{
    public static BudgetResponse ToResponse(this Budget budget)
    {
        return new BudgetResponse(
            budget.Id,
            budget.Year,
            budget.Month,
            budget.LimitAmount.ToMoney(),
            budget.CategoryId,
            budget.Category.Name);
    }
}
