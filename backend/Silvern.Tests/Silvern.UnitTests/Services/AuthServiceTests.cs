using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shouldly;
using Silvern.Application.DTOs.Request.Auth;
using Silvern.Application.DTOs.Response.Auth;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Services;
using Silvern.Application.Validators.Auth;
using Silvern.Domain.Entities;

namespace Silvern.UnitTests.Services;

public class AuthServiceTests
{
    private const string DemoName = "Usuario Demo";
    private const string DemoEmail = "demo@silvern.test";
    private const string DemoPassword = "Clave1234";
    private const string StoredHash = "hash-guardado";
    private const string BcryptPrefix = "$2";
    private const int BcryptHashLength = 60;
    private const string EmailAlreadyRegisteredMessage = "Ya existe una cuenta con ese correo";
    private const string InvalidCredentialsMessage = "Correo o contraseña incorrectos";
    private const string InvalidSessionMessage = "La sesión no es válida";

    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenService _tokenService = Substitute.For<ITokenService>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(
            _userRepository,
            _unitOfWork,
            _passwordHasher,
            _tokenService,
            _currentUserService,
            new RegisterRequestValidator(),
            new LoginRequestValidator());
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static bool IsBcryptShaped(string hash)
    {
        return hash.StartsWith(BcryptPrefix, StringComparison.Ordinal) && hash.Length == BcryptHashLength;
    }

    [Fact]
    public async Task RegisterAsync_ExistingEmail_ThrowsConflictException()
    {
        _userRepository.ExistsByEmailAsync(DemoEmail, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<ConflictException>(
            () => _service.RegisterAsync(new RegisterRequest(DemoName, DemoEmail, DemoPassword), Token));

        exception.Message.ShouldBe(EmailAlreadyRegisteredMessage);
        await _userRepository.DidNotReceive().AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-AUT-10")]
    [Fact]
    public async Task RegisterAsync_ValidRequest_StoresHashFromHasherAndReturnsNoPassword()
    {
        _passwordHasher.Hash(DemoPassword).Returns(StoredHash);

        var response = await _service.RegisterAsync(
            new RegisterRequest(DemoName, "  Demo@Silvern.TEST ", DemoPassword), Token);

        await _userRepository.Received(1).AddAsync(
            Arg.Is<User>(user => user.PasswordHash == StoredHash && user.Email == DemoEmail),
            Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        response.Name.ShouldBe(DemoName);
        response.Email.ShouldBe(DemoEmail);
        typeof(UserResponse).GetProperties()
            .ShouldNotContain(property => property.Name.Contains("Password"));
    }

    [Fact]
    public async Task RegisterAsync_InvalidRequest_ThrowsValidationExceptionWithoutQueryingData()
    {
        await Should.ThrowAsync<ValidationException>(
            () => _service.RegisterAsync(new RegisterRequest("", DemoEmail, DemoPassword), Token));

        await _userRepository.DidNotReceive().ExistsByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RegisterAsync_ConcurrentDuplicateOnSave_ThrowsEmailAlreadyRegisteredMessage()
    {
        _passwordHasher.Hash(DemoPassword).Returns(StoredHash);
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException("mensaje interno del proveedor"));

        var exception = await Should.ThrowAsync<ConflictException>(
            () => _service.RegisterAsync(new RegisterRequest(DemoName, DemoEmail, DemoPassword), Token));

        exception.Message.ShouldBe(EmailAlreadyRegisteredMessage);
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ThrowsUnauthorizedAndVerifiesAgainstDecoyHash()
    {
        _userRepository.GetByEmailAsync(DemoEmail, Arg.Any<CancellationToken>()).Returns((User?)null);

        var exception = await Should.ThrowAsync<UnauthorizedException>(
            () => _service.LoginAsync(new LoginRequest(DemoEmail, DemoPassword), Token));

        exception.Message.ShouldBe(InvalidCredentialsMessage);
        _passwordHasher.Received(1).Verify(DemoPassword, Arg.Is<string>(hash => IsBcryptShaped(hash)));
        _tokenService.DidNotReceive().GenerateToken(Arg.Any<User>());
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsSameMessageAsUnknownEmail()
    {
        var user = new User(DemoName, DemoEmail, StoredHash);
        _userRepository.GetByEmailAsync(DemoEmail, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.Verify(DemoPassword, StoredHash).Returns(false);

        var exception = await Should.ThrowAsync<UnauthorizedException>(
            () => _service.LoginAsync(new LoginRequest(DemoEmail, DemoPassword), Token));

        exception.Message.ShouldBe(InvalidCredentialsMessage);
        _tokenService.DidNotReceive().GenerateToken(Arg.Any<User>());
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsTokenAndUserData()
    {
        var user = new User(DemoName, DemoEmail, StoredHash);
        var expiresAt = DateTime.UtcNow.AddMinutes(60);
        _userRepository.GetByEmailAsync(DemoEmail, Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.Verify(DemoPassword, StoredHash).Returns(true);
        _tokenService.GenerateToken(user).Returns(new TokenResult("token-demo", expiresAt));

        var response = await _service.LoginAsync(new LoginRequest(" Demo@Silvern.TEST", DemoPassword), Token);

        response.Token.ShouldBe("token-demo");
        response.ExpiresAt.ShouldBe(expiresAt);
        response.User.Email.ShouldBe(DemoEmail);
        response.User.Name.ShouldBe(DemoName);
    }

    [Fact]
    public async Task GetCurrentUserAsync_UnknownUser_ThrowsUnauthorizedException()
    {
        _currentUserService.UserId.Returns(99);
        _userRepository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((User?)null);

        var exception = await Should.ThrowAsync<UnauthorizedException>(
            () => _service.GetCurrentUserAsync(Token));

        exception.Message.ShouldBe(InvalidSessionMessage);
    }

    [Fact]
    public async Task GetCurrentUserAsync_ExistingUser_ReturnsOwnData()
    {
        var user = new User(DemoName, DemoEmail, StoredHash);
        _currentUserService.UserId.Returns(7);
        _userRepository.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(user);

        var response = await _service.GetCurrentUserAsync(Token);

        response.Email.ShouldBe(DemoEmail);
    }
}
