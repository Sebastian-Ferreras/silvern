using Silvern.Application.Validators.Expenses;

namespace Silvern.Application.Mappings;

public static class MoneyMappings
{
    private const decimal ScaleTwoZero = 0.00m;

    // SQLite guarda el decimal como texto y pierde los ceros finales; sumar 0.00 fuerza la escala 2 al serializar
    public static decimal ToMoney(this decimal amount)
    {
        return decimal.Round(amount, ExpenseValidationRules.AmountScale) + ScaleTwoZero;
    }
}
