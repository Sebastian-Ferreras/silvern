using Silvern.Domain.Common;
using Silvern.Domain.Enums;
using Silvern.Domain.Exceptions;

namespace Silvern.Domain.Entities;

public class Expense : BaseEntity, IUserOwnedEntity
{
    private const string AmountPositiveMessage = "El monto debe ser mayor que cero";
    private const string PaymentMethodInvalidMessage = "El método de pago no es válido";
    private const string CategoryInvalidMessage = "La categoría no es válida";

    public decimal Amount { get; private set; }

    public DateOnly Date { get; private set; }

    public string? Description { get; private set; }

    public PaymentMethod PaymentMethod { get; private set; }

    public int CategoryId { get; private set; }

    public Category Category { get; private set; } = null!;

    public int UserId { get; private set; }

    // EF Core necesita un constructor sin parametros para materializar la entidad
    private Expense()
    {
    }

    public Expense(
        decimal amount,
        DateOnly date,
        string? description,
        PaymentMethod paymentMethod,
        Category category,
        int userId)
    {
        UserId = userId;
        Apply(amount, date, description, paymentMethod, category);
    }

    public void Update(
        decimal amount,
        DateOnly date,
        string? description,
        PaymentMethod paymentMethod,
        Category category)
    {
        Apply(amount, date, description, paymentMethod, category);
    }

    private void Apply(
        decimal amount,
        DateOnly date,
        string? description,
        PaymentMethod paymentMethod,
        Category category)
    {
        if (amount <= 0)
        {
            throw new BusinessRuleException(AmountPositiveMessage);
        }

        if (!Enum.IsDefined(paymentMethod))
        {
            throw new BusinessRuleException(PaymentMethodInvalidMessage);
        }

        // Una categoria ajena no debe distinguirse de una inexistente
        if (category.UserId != UserId)
        {
            throw new BusinessRuleException(CategoryInvalidMessage);
        }

        Amount = amount;
        Date = date;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        PaymentMethod = paymentMethod;
        Category = category;
        CategoryId = category.Id;
    }
}
