namespace Silvern.Application.DTOs.Request.Auth;

// Se usa record porque es un DTO inmutable que solo transporta datos, con igualdad por valor y sin codigo repetitivo
// Se sobrescribe ToString porque el de un record imprime todas las propiedades y la contrasena saldria en los logs
public record RegisterRequest(string Name, string Email, string Password)
{
    private const string RedactedText = "RegisterRequest { Name, Email, Password = *** }";

    public override string ToString() => RedactedText;
}
