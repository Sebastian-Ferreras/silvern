using Silvern.Application.DTOs.Response.Incomes;
using Silvern.Domain.Entities;

namespace Silvern.Application.Mappings;

public static class IncomeMappings
{
    public static IncomeResponse ToResponse(this Income income)
    {
        return new IncomeResponse(
            income.Id,
            income.Amount.ToMoney(),
            income.Date,
            income.Source,
            income.Description);
    }
}
