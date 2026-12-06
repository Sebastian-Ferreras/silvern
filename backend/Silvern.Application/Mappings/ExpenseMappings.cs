using Silvern.Application.DTOs.Response.Expenses;
using Silvern.Domain.Entities;

namespace Silvern.Application.Mappings;

public static class ExpenseMappings
{
    public static ExpenseResponse ToResponse(this Expense expense)
    {
        return new ExpenseResponse(
            expense.Id,
            expense.Amount.ToMoney(),
            expense.Date,
            expense.Description,
            expense.CategoryId,
            expense.Category.Name,
            expense.PaymentMethod);
    }
}
