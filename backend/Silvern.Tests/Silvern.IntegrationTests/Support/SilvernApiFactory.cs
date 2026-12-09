using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Silvern.Infrastructure.Persistence;

namespace Silvern.IntegrationTests.Support;

public sealed class SilvernApiFactory : WebApplicationFactory<Program>
{
    private const string TestJwtKey = "integration-tests-jwt-key-0123456789-abcdef";
    private const int TestPermitLimit = 100000;

    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public SilvernApiFactory()
    {
        // La base en memoria vive mientras la conexion siga abierta
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // UseSetting llega a la configuracion antes de que Program la lea al registrar servicios
        builder.UseSetting("RateLimiting:Auth:PermitLimit", TestPermitLimit.ToString());

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            // Gana a un .env local y no depende de que exista en CI
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = TestJwtKey,
                // Las pruebas corren en Development y el usuario demo haria fallar el registro con 409
                ["Seed:Enabled"] = "false"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
