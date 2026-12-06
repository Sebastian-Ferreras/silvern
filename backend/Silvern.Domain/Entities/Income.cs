using Silvern.Domain.Common;
using Silvern.Domain.Exceptions;

namespace Silvern.Domain.Entities;

public class Income : BaseEntity, IUserOwnedEntity
{
    private const string AmountPositiveMessage = "El monto debe ser mayor que cero";
    private const string SourceRequiredMessage = "La fuente es obligatoria";

    public decimal Amount { get; private set; }

    public DateOnly Date { get; private set; }

    public string Source { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public int UserId { get; private set; }

    // EF Core necesita un constructor sin parametros para materializar la entidad
    private Income()
    {
    }

    public Income(decimal amount, DateOnly date, string source, string? description, int userId)
    {
        UserId = userId;
        Apply(amount, date, source, description);
    }

    public void Update(decimal amount, DateOnly date, string source, string? description)
    {
        Apply(amount, date, source, description);
    }

    private void Apply(decimal amount, DateOnly date, string source, string? description)
    {
        if (amount <= 0)
        {
            throw new BusinessRuleException(AmountPositiveMessage);
        }

        if (string.IsNullOrWhiteSpace(source))
        {
            throw new BusinessRuleException(SourceRequiredMessage);
        }

        Amount = amount;
        Date = date;
        Source = source.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
