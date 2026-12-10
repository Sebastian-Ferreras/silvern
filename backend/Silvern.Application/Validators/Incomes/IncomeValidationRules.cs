namespace Silvern.Application.Validators.Incomes;

// Centraliza los limites para que el validator y la configuracion de la tabla usen los mismos valores
public static class IncomeValidationRules
{
    public const int SourceMaxLength = 100;
    public const int DescriptionMaxLength = 200;
    public const int AmountPrecision = 18;
    public const int AmountScale = 2;
}
