using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.DTOs.Response.Auth;
using Silvern.Infrastructure.Persistence;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class AuthEndpointsTests
{
    private const int TokenMinutes = 60;
    private static readonly TimeSpan ExpiryTolerance = TimeSpan.FromMinutes(2);

    [Trait("Case", "CP-AUT-01")]
    [Fact]
    public async Task Register_ValidRequest_ReturnsCreatedWithUserData()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        const string email = AuthTestHelper.DemoEmail;

        var response = await client.PostRegisterAsync(AuthTestHelper.DemoName, email, AuthTestHelper.DemoPassword, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var user = await response.Content.ReadFromJsonAsync<UserResponse>(TestContext.Current.CancellationToken);
        user.ShouldNotBeNull();
        user.Id.ShouldBeGreaterThan(0);
        user.Name.ShouldBe(AuthTestHelper.DemoName);
        user.Email.ShouldBe(email);
    }

    [Trait("Case", "CP-AUT-02")]
    [Fact]
    public async Task Register_SameEmailWithDifferentCase_ReturnsConflict()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        const string email = AuthTestHelper.DemoEmail;
        await client.RegisterUserAsync(email);

        var response = await client.PostRegisterAsync(AuthTestHelper.DemoName, email.ToUpperInvariant(), AuthTestHelper.DemoPassword, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await ReadJsonAsync(response);
        problem.GetProperty("detail").GetString().ShouldBe("Ya existe una cuenta con ese correo");
    }

    [Trait("Case", "CP-AUT-03")]
    [Theory]
    [InlineData(AuthTestHelper.DemoName, "Clave12", "Password", "La contraseña debe tener al menos 8 caracteres")]
    [InlineData(AuthTestHelper.DemoName, "SoloLetras", "Password", "La contraseña debe incluir al menos un número")]
    [InlineData(AuthTestHelper.DemoName, "12345678", "Password", "La contraseña debe incluir al menos una letra")]
    [InlineData(AuthTestHelper.DemoName, "Clave1234567890123456789012345678901234567890123456789012345678901234567890123", "Password", "La contraseña es demasiado larga")]
    [InlineData(AuthTestHelper.DemoName, "", "Password", "La contraseña es obligatoria")]
    [InlineData("", AuthTestHelper.DemoPassword, "Name", "El nombre es obligatorio")]
    public async Task Register_InvalidField_ReturnsBadRequestWithRuleMessage(
        string name,
        string password,
        string expectedField,
        string expectedMessage)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostRegisterAsync(name, AuthTestHelper.DemoEmail, password, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await ReadJsonAsync(response)).GetProperty("errors");
        errors.EnumerateObject().Select(property => property.Name).ShouldBe([expectedField]);
        errors.GetProperty(expectedField).EnumerateArray().Select(message => message.GetString()).ShouldBe([expectedMessage]);
    }

    [Fact]
    public async Task Register_InvalidEmail_ReturnsBadRequestWithEmailMessage()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostRegisterAsync(AuthTestHelper.DemoName, "correo-invalido", AuthTestHelper.DemoPassword, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await ReadJsonAsync(response)).GetProperty("errors");
        errors.GetProperty("Email").EnumerateArray().Select(message => message.GetString())
            .ShouldBe(["El correo no tiene un formato válido"]);
    }

    [Trait("Case", "CP-AUT-10")]
    [Fact]
    public async Task Register_ValidRequest_StoresBcryptHashAndNeverReturnsPassword()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        const string email = AuthTestHelper.DemoEmail;

        var response = await client.PostRegisterAsync(AuthTestHelper.DemoName, email, AuthTestHelper.DemoPassword, TestContext.Current.CancellationToken);

        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        body.ShouldNotContain(AuthTestHelper.DemoPassword);
        body.ShouldNotContain("password", Case.Insensitive);

        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var stored = context.Users.Single(user => user.Email == email);
        stored.PasswordHash.ShouldNotBe(AuthTestHelper.DemoPassword);
        BCrypt.Net.BCrypt.Verify(AuthTestHelper.DemoPassword, stored.PasswordHash).ShouldBeTrue();
    }

    [Trait("Case", "CP-AUT-04")]
    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenExpiringInAboutAnHourAndUserData()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var registered = await client.RegisterUserAsync();

        var response = await client.PostLoginAsync(AuthTestHelper.DemoEmail, AuthTestHelper.DemoPassword, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(TestContext.Current.CancellationToken);
        auth.ShouldNotBeNull();
        auth.Token.ShouldNotBeNullOrWhiteSpace();
        auth.ExpiresAt.ShouldBe(DateTime.UtcNow.AddMinutes(TokenMinutes), ExpiryTolerance);
        auth.User.Id.ShouldBe(registered.Id);
        auth.User.Email.ShouldBe(AuthTestHelper.DemoEmail);
    }

    [Trait("Case", "CP-AUT-05")]
    [Fact]
    public async Task Login_UnknownEmailAndWrongPassword_ReturnUnauthorizedWithSameDetail()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        await client.RegisterUserAsync();

        var unknownEmail = await client.PostLoginAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.DemoPassword, TestContext.Current.CancellationToken);
        var wrongPassword = await client.PostLoginAsync(AuthTestHelper.DemoEmail, "Otra1234", TestContext.Current.CancellationToken);

        unknownEmail.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        wrongPassword.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        var unknownDetail = (await ReadJsonAsync(unknownEmail)).GetProperty("detail").GetString();
        var wrongDetail = (await ReadJsonAsync(wrongPassword)).GetProperty("detail").GetString();
        unknownDetail.ShouldBe("Correo o contraseña incorrectos");
        wrongDetail.ShouldBe(unknownDetail);
    }

    [Trait("Case", "CP-AUT-06")]
    [Fact]
    public async Task GetCurrentUser_ValidToken_ReturnsOwnData()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var registered = await client.RegisterUserAsync();
        var auth = await client.LoginUserAsync(AuthTestHelper.DemoEmail);

        var response = await client.GetWithTokenAsync(AuthTestHelper.CurrentUserUrl, auth.Token);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var user = await response.Content.ReadFromJsonAsync<UserResponse>(TestContext.Current.CancellationToken);
        user.ShouldNotBeNull();
        user.Id.ShouldBe(registered.Id);
        user.Name.ShouldBe(AuthTestHelper.DemoName);
        user.Email.ShouldBe(AuthTestHelper.DemoEmail);
    }

    [Trait("Case", "CP-AUT-06")]
    [Fact]
    public async Task GetCurrentUser_TokensOfTwoUsers_ReturnEachOwnData()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var tokenA = await client.RegisterAndGetTokenAsync();
        var tokenB = await client.RegisterAndGetTokenAsync(AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);

        var responseA = await client.GetWithTokenAsync(AuthTestHelper.CurrentUserUrl, tokenA);
        var responseB = await client.GetWithTokenAsync(AuthTestHelper.CurrentUserUrl, tokenB);

        var userA = await responseA.Content.ReadFromJsonAsync<UserResponse>(TestContext.Current.CancellationToken);
        var userB = await responseB.Content.ReadFromJsonAsync<UserResponse>(TestContext.Current.CancellationToken);
        userA!.Email.ShouldBe(AuthTestHelper.DemoEmail);
        userB!.Email.ShouldBe(AuthTestHelper.OtherDemoEmail);
        userA.Id.ShouldNotBe(userB.Id);
    }

    [Trait("Case", "CP-AUT-07")]
    [Fact]
    public async Task GetCurrentUser_WithoutToken_ReturnsUnauthorizedProblem()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(AuthTestHelper.CurrentUserUrl, TestContext.Current.CancellationToken);

        await AssertUnauthorizedProblemAsync(response, "Debes iniciar sesión para acceder a este recurso");
    }

    [Trait("Case", "CP-AUT-07")]
    [Fact]
    public async Task GetCurrentUser_TamperedToken_ReturnsUnauthorizedProblem()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        var tampered = token[..^4] + (token.EndsWith("AAAA", StringComparison.Ordinal) ? "BBBB" : "AAAA");

        var response = await client.GetWithTokenAsync(AuthTestHelper.CurrentUserUrl, tampered);

        await AssertUnauthorizedProblemAsync(response, "Debes iniciar sesión para acceder a este recurso");
    }

    [Trait("Case", "CP-AUT-07")]
    [Fact]
    public async Task GetCurrentUser_TokenOfDeletedUser_ReturnsUnauthorizedProblem()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        var token = await client.RegisterAndGetTokenAsync();
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Users.RemoveRange(context.Users);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var response = await client.GetWithTokenAsync(AuthTestHelper.CurrentUserUrl, token);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        var problem = await ReadJsonAsync(response);
        problem.GetProperty("title").GetString().ShouldBe("No autorizado");
        problem.GetProperty("detail").GetString().ShouldBe("La sesión no es válida");
    }

    [Trait("Case", "CP-AUT-09")]
    [Theory]
    [InlineData(AuthTestHelper.RegisterUrl)]
    [InlineData(AuthTestHelper.LoginUrl)]
    public async Task Post_EmptyBody_ReturnsBadRequestInSpanish(string url)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        using var content = new StringContent(string.Empty, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

        await AssertInvalidBodyAsync(response);
    }

    [Trait("Case", "CP-AUT-09")]
    [Theory]
    [InlineData(AuthTestHelper.RegisterUrl)]
    [InlineData(AuthTestHelper.LoginUrl)]
    public async Task Post_MalformedJson_ReturnsBadRequestInSpanish(string url)
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();
        using var content = new StringContent("{ no es json", Encoding.UTF8, "application/json");

        var response = await client.PostAsync(url, content, TestContext.Current.CancellationToken);

        await AssertInvalidBodyAsync(response);
    }

    [Fact]
    public async Task Login_EmptyFields_ReturnsOneRequiredErrorPerField()
    {
        await using var factory = new SilvernApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostLoginAsync(string.Empty, string.Empty, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var errors = (await ReadJsonAsync(response)).GetProperty("errors");
        errors.EnumerateObject().Select(property => property.Name).ShouldBe(["Email", "Password"], ignoreOrder: true);
        foreach (var property in errors.EnumerateObject())
        {
            property.Value.GetArrayLength().ShouldBe(1);
        }
    }

    private static async Task AssertUnauthorizedProblemAsync(HttpResponseMessage response, string expectedDetail)
    {
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        var problem = await ReadJsonAsync(response);
        problem.GetProperty("title").GetString().ShouldBe("No autorizado");
        problem.GetProperty("detail").GetString().ShouldBe(expectedDetail);
    }

    private static async Task AssertInvalidBodyAsync(HttpResponseMessage response)
    {
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await ReadJsonAsync(response);
        problem.GetProperty("title").GetString().ShouldBe("La solicitud no es válida");
        problem.GetProperty("detail").GetString().ShouldBe("El cuerpo de la solicitud falta o no tiene un formato JSON válido");
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
    }
}
