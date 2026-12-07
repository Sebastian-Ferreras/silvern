namespace Silvern.Application.Validators.Budgets;

// Centraliza los limites para que el validator y la configuracion de la tabla usen los mismos valores
public static class BudgetValidationRules
{
    public const int MinYear = 2000;
    public const int MaxYear = 2100;
    public const int MinMonth = 1;
    public const int MaxMonth = 12;
    public const int LimitPrecision = 18;
    public const int LimitScale = 2;
}
