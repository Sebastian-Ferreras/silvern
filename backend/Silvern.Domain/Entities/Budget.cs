using Silvern.Domain.Common;
using Silvern.Domain.Exceptions;

namespace Silvern.Domain.Entities;

public class Budget : BaseEntity, IUserOwnedEntity
{
    private const int MinMonth = 1;
    private const int MaxMonth = 12;
    private const string MonthInvalidMessage = "El mes debe estar entre 1 y 12";
    private const string LimitPositiveMessage = "El límite debe ser mayor que cero";
    private const string CategoryInvalidMessage = "La categoría no es válida";

    public int Year { get; private set; }

    public int Month { get; private set; }

    public decimal LimitAmount { get; private set; }

    public int CategoryId { get; private set; }

    public Category Category { get; private set; } = null!;

    public int UserId { get; private set; }

    // EF Core necesita un constructor sin parametros para materializar la entidad
    private Budget()
    {
    }

    public Budget(int year, int month, decimal limitAmount, Category category, int userId)
    {
        UserId = userId;
        Apply(year, month, limitAmount, category);
    }

    public void Update(int year, int month, decimal limitAmount, Category category)
    {
        Apply(year, month, limitAmount, category);
    }

    private void Apply(int year, int month, decimal limitAmount, Category category)
    {
        if (month < MinMonth || month > MaxMonth)
        {
            throw new BusinessRuleException(MonthInvalidMessage);
        }

        if (limitAmount <= 0)
        {
            throw new BusinessRuleException(LimitPositiveMessage);
        }

        // Una categoria ajena no debe distinguirse de una inexistente
        if (category.UserId != UserId)
        {
            throw new BusinessRuleException(CategoryInvalidMessage);
        }

        Year = year;
        Month = month;
        LimitAmount = limitAmount;
        Category = category;
        CategoryId = category.Id;
    }
}
