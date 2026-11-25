using Silvern.Application.Interfaces.Security;

namespace Silvern.Infrastructure.Security;

public class BcryptPasswordHasher : IPasswordHasher
{
    // Debe coincidir con el costo de DummyPasswordHash en AuthService para que el login tarde lo mismo exista o no el correo
    private const int WorkFactor = 12;

    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
    }

    public bool Verify(string password, string passwordHash)
    {
        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }
}
