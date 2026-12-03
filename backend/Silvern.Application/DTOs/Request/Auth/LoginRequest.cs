namespace Silvern.Application.DTOs.Request.Auth;

public record LoginRequest(string? Email, string? Password)
{
    private const string RedactedText = "LoginRequest { Email, Password = *** }";

    public override string ToString() => RedactedText;
}
