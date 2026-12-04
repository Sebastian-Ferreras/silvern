using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.DTOs.Response.Auth;
using Silvern.Infrastructure.Persistence;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class AuthEndpointsTests
{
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

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
    }
}
