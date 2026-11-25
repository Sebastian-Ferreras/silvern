using Silvern.Domain.Common;
using Silvern.Domain.Exceptions;

namespace Silvern.Domain.Entities;

public class User : BaseEntity
{
    private const string NameRequiredMessage = "El nombre es obligatorio";
    private const string EmailRequiredMessage = "El correo es obligatorio";
    private const string PasswordHashRequiredMessage = "El hash de la contraseña es obligatorio";

    public string Name { get; private set; } = null!;

    public string Email { get; private set; } = null!;

    // Solo el hash BCrypt, nunca la contrasena en texto plano
    public string PasswordHash { get; private set; } = null!;

    // EF Core necesita un constructor sin parametros para materializar la entidad
    private User()
    {
    }

    public User(string name, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException(NameRequiredMessage);
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new BusinessRuleException(EmailRequiredMessage);
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new BusinessRuleException(PasswordHashRequiredMessage);
        }

        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
    }
}
