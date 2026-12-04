using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Shouldly;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Endpoints;

public class AuthRateLimitTests
{
    private const int RealPermitLimit = 10;

    [Trait("Case", "CP-AUT-08")]
    [Fact]
    public async Task Login_ExceedingAttemptLimit_ReturnsTooManyRequestsWithRetryAfter()
    {
        await using var factory = new SilvernApiFactory();
        // En TestServer todas las peticiones comparten la particion "unknown", asi que el limite real se prueba con un host propio
        await using var limitedFactory = factory.WithWebHostBuilder(builder =>
            builder.UseSetting("RateLimiting:Auth:PermitLimit", RealPermitLimit.ToString()));
        using var client = limitedFactory.CreateClient();

        for (var attempt = 1; attempt <= RealPermitLimit; attempt++)
        {
            var allowed = await client.PostLoginAsync(AuthTestHelper.DemoEmail, AuthTestHelper.DemoPassword, TestContext.Current.CancellationToken);
            allowed.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        }

        var response = await client.PostLoginAsync(AuthTestHelper.DemoEmail, AuthTestHelper.DemoPassword, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        response.Headers.RetryAfter.ShouldNotBeNull();
        response.Headers.RetryAfter.Delta.ShouldNotBeNull();
        response.Headers.RetryAfter.Delta.Value.TotalSeconds.ShouldBeGreaterThan(0);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        problem.GetProperty("title").GetString().ShouldBe("Demasiados intentos");
        problem.GetProperty("detail").GetString().ShouldBe("Superaste el número de intentos permitidos. Inténtalo de nuevo más tarde");
    }
}
