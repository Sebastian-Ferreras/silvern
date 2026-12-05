using System.Net.Http.Headers;
using System.Net.Http.Json;
using Silvern.Application.DTOs.Request.Auth;
using Silvern.Application.DTOs.Response.Auth;

namespace Silvern.IntegrationTests.Support;

public static class AuthTestHelper
{
    public const string RegisterUrl = "/api/auth/register";
    public const string LoginUrl = "/api/auth/login";
    public const string CurrentUserUrl = "/api/auth/me";
    public const string DemoName = "Usuario Demo";
    public const string DemoEmail = "demo@silvern.test";
    public const string DemoPassword = "Clave1234";
    public const string OtherDemoName = "Otro Usuario Demo";
    public const string OtherDemoEmail = "otro.demo@silvern.test";

    public static Task<HttpResponseMessage> PostRegisterAsync(
        this HttpClient client,
        string? name,
        string? email,
        string? password,
        CancellationToken cancellationToken)
    {
        return client.PostAsJsonAsync(RegisterUrl, new RegisterRequest(name, email, password), cancellationToken);
    }

    public static Task<HttpResponseMessage> PostLoginAsync(
        this HttpClient client,
        string? email,
        string? password,
        CancellationToken cancellationToken)
    {
        return client.PostAsJsonAsync(LoginUrl, new LoginRequest(email, password), cancellationToken);
    }

    public static async Task<UserResponse> RegisterUserAsync(
        this HttpClient client,
        string email = DemoEmail,
        string password = DemoPassword,
        string name = DemoName)
    {
        var response = await client.PostRegisterAsync(name, email, password, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<UserResponse>(TestContext.Current.CancellationToken))!;
    }

    public static async Task<AuthResponse> LoginUserAsync(
        this HttpClient client,
        string email,
        string password = DemoPassword)
    {
        var response = await client.PostLoginAsync(email, password, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<AuthResponse>(TestContext.Current.CancellationToken))!;
    }

    public static async Task<string> RegisterAndGetTokenAsync(this HttpClient client, string email = DemoEmail, string name = DemoName)
    {
        var user = await client.RegisterUserAsync(email, name: name);
        var auth = await client.LoginUserAsync(user.Email);

        return auth.Token;
    }

    public static async Task<HttpResponseMessage> GetWithTokenAsync(
        this HttpClient client,
        string url,
        string token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await client.SendAsync(request, TestContext.Current.CancellationToken);
    }

    public static async Task<HttpResponseMessage> SendWithTokenAsync(
        this HttpClient client,
        HttpMethod method,
        string url,
        string token,
        object? body = null)
    {
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return await client.SendAsync(request, TestContext.Current.CancellationToken);
    }
}
