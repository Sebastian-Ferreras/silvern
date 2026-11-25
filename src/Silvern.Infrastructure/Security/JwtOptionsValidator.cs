using Microsoft.Extensions.Options;

namespace Silvern.Infrastructure.Security;

public class JwtOptionsValidator : IValidateOptions<JwtOptions>
{
    private const string InvalidKeyMessage = "Falta Jwt__Key o tiene menos de 32 caracteres; definala en el archivo .env o como variable de entorno";
    private const string MissingIssuerMessage = "La configuracion Jwt requiere Issuer";
    private const string MissingAudienceMessage = "La configuracion Jwt requiere Audience";
    private const string InvalidExpirationMessage = "La configuracion Jwt requiere ExpirationMinutes mayor que cero";

    public ValidateOptionsResult Validate(string? name, JwtOptions options)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(options.Key) || options.Key.Length < JwtOptions.MinKeyLength)
        {
            errors.Add(InvalidKeyMessage);
        }

        if (string.IsNullOrWhiteSpace(options.Issuer))
        {
            errors.Add(MissingIssuerMessage);
        }

        if (string.IsNullOrWhiteSpace(options.Audience))
        {
            errors.Add(MissingAudienceMessage);
        }

        if (options.ExpirationMinutes <= 0)
        {
            errors.Add(InvalidExpirationMessage);
        }

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
