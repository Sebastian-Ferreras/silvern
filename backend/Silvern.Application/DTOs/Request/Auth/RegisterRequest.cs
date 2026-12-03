namespace Silvern.Application.DTOs.Request.Auth;

public record RegisterRequest(string? Name, string? Email, string? Password)
{
    private const string RedactedText = "RegisterRequest { Name, Email, Password = *** }";

    public override string ToString() => RedactedText;
}
