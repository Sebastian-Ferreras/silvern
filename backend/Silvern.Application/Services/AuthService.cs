using FluentValidation;
using Silvern.Application.DTOs.Request.Auth;
using Silvern.Application.DTOs.Response.Auth;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Interfaces.Services;
using Silvern.Application.Mappings;
using Silvern.Domain.Entities;
using ValidationException = Silvern.Application.Exceptions.ValidationException;

namespace Silvern.Application.Services;

public class AuthService(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    ICurrentUserService currentUserService,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator) : IAuthService
{
    // Se verifica contra este hash cuando el correo no existe, para que el tiempo de respuesta no revele que correos estan registrados
    private const string DummyPasswordHash = "$2a$12$abcdefghijklmnopqrstuuABCDEFGHIJKLMNOPQRSTUVWXYZ01234";
    private const string EmailAlreadyRegisteredMessage = "Ya existe una cuenta con ese correo";
    private const string InvalidCredentialsMessage = "Correo o contraseña incorrectos";
    private const string InvalidSessionMessage = "La sesión no es válida";

    public async Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedRequest = request with
        {
            Name = Normalize(request.Name),
            Email = NormalizeEmail(request.Email)
        };

        await ValidateAsync(registerValidator, normalizedRequest, cancellationToken);

        if (await userRepository.ExistsByEmailAsync(normalizedRequest.Email, cancellationToken))
        {
            throw new ConflictException(EmailAlreadyRegisteredMessage);
        }

        var passwordHash = passwordHasher.Hash(normalizedRequest.Password);
        var user = new User(normalizedRequest.Name, normalizedRequest.Email, passwordHash);

        await userRepository.AddAsync(user, cancellationToken);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConflictException)
        {
            // Dos registros simultaneos con el mismo correo pasan la consulta previa y el segundo choca con el indice unico
            throw new ConflictException(EmailAlreadyRegisteredMessage);
        }

        return user.ToResponse();
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedRequest = request with
        {
            Email = NormalizeEmail(request.Email),
            Password = request.Password ?? string.Empty
        };

        await ValidateAsync(loginValidator, normalizedRequest, cancellationToken);

        var user = await userRepository.GetByEmailAsync(normalizedRequest.Email, cancellationToken);

        if (user is null)
        {
            passwordHasher.Verify(normalizedRequest.Password, DummyPasswordHash);
            throw new UnauthorizedException(InvalidCredentialsMessage);
        }

        if (!passwordHasher.Verify(normalizedRequest.Password, user.PasswordHash))
        {
            throw new UnauthorizedException(InvalidCredentialsMessage);
        }

        var token = tokenService.GenerateToken(user);

        return new AuthResponse(token.Token, token.ExpiresAt, user.ToResponse());
    }

    public async Task<UserResponse> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(currentUserService.UserId, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedException(InvalidSessionMessage);
        }

        return user.ToResponse();
    }

    private static string Normalize(string? value)
    {
        return value?.Trim() ?? string.Empty;
    }

    private static string NormalizeEmail(string? email)
    {
        return Normalize(email).ToLowerInvariant();
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T request, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(request, cancellationToken);

        if (result.IsValid)
        {
            return;
        }

        var errors = result.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());

        throw new ValidationException(errors);
    }
}
