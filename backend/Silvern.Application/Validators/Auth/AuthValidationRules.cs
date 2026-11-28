namespace Silvern.Application.Validators.Auth;

// Centraliza los limites de los campos de usuario para que el validator y la configuracion de la tabla usen el mismo valor y no se desfasen
public static class AuthValidationRules
{
    public const int NameMinLength = 2;
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 254;
    public const int PasswordMinLength = 8;
    public const int PasswordMaxBytes = 72;
}
